using System;
using System.Collections;
using System.Collections.Generic;
using Inventor;
using InventorAddins.Core.Config;
using InventorAddins.Core.Constants;
using InventorAddins.Core.Interop;
using InventorAddins.Core.Logger;

namespace SmartVisibility.Internal.Services;

public class VisibilityService
{
    private readonly Inventor.Application _app;
    private readonly ISmartLogger _logger;
    private readonly UndoRedoManager _undoRedo = new(maxDepth: 10);
    private VisibilitySnapshot _originalSnapshot = new();
    private bool _originalCaptured = false;
    private bool _masterConfirmedThisSession;

    public VisibilityService(Inventor.Application app, ISmartLogger logger)
    {
        _app = app ?? throw new ArgumentNullException(nameof(app));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    public AddInSettings Settings { get; } = AddInSettings.Load();

    public bool CanUndo => _undoRedo.CanUndo;
    public bool CanRedo => _undoRedo.CanRedo;

    public bool NeedsMasterConfirmation()
    {
        var anchor = AnchorResolver.Resolve(_app);
        return anchor != null && !_masterConfirmedThisSession && VisibilityGuards.IsActiveRepMaster(anchor);
    }

    public void ConfirmMasterForSession() => _masterConfirmedThisSession = true;

    public void CaptureOriginalState()
    {
        var anchor = AnchorResolver.Resolve(_app);
        if (anchor == null) return;

        _originalSnapshot = CaptureCurrentState(anchor.Definition);
        _originalCaptured = true;
        _logger.Info($"Original state captured for {anchor.Document.DisplayName}");
    }

    public void CaptureStateBeforeMutation()
    {
        var anchor = AnchorResolver.Resolve(_app);
        if (anchor == null) return;

        _undoRedo.Push(CaptureCurrentState(anchor.Definition));
    }

    public OperationResult HideReferenceGeometry() => MutateReferenceLayer(true, keepOrigin: false);
    public OperationResult ShowReferenceGeometry() => MutateReferenceLayer(false, keepOrigin: false);
    public OperationResult HideReferenceGeometryExceptOrigin() => MutateReferenceLayer(true, keepOrigin: true);
    public OperationResult ShowReferenceGeometryExceptOrigin() => MutateReferenceLayer(false, keepOrigin: true);

    private OperationResult MutateReferenceLayer(bool hide, bool keepOrigin)
    {
        var anchor = AnchorResolver.Resolve(_app);
        var guard = VisibilityGuards.Check(anchor);
        if (!guard.IsOk) return OperationResult.Fail(guard.Message);

        try
        {
            // Capture state BEFORE mutation
            _undoRedo.Push(CaptureCurrentState(anchor!.Definition));

            using var scope = new InventorOperationScope(_app, anchor.Document, hide ? "Hide Reference Geometry" : "Show Reference Geometry");
            var def = anchor.Definition;
            int planes = 0, axes = 0, points = 0, ucs = 0, sketches = 0, workSurfaces = 0, originKept = 0;

            int i = 0;
            foreach (WorkPlane wp in GetWorkPlanes(def))
            {
                i++;
                bool isOrigin = i <= AppConstants.Limits.OriginPlaneCount;
                wp.Visible = hide ? (isOrigin && keepOrigin) : true;
                if (hide && isOrigin && keepOrigin) originKept++;
                planes++;
            }

            i = 0;
            foreach (WorkAxis wa in GetWorkAxes(def))
            {
                i++;
                bool isOrigin = i <= AppConstants.Limits.OriginAxisCount;
                wa.Visible = hide ? (isOrigin && keepOrigin) : true;
                if (hide && isOrigin && keepOrigin) originKept++;
                axes++;
            }

            i = 0;
            foreach (WorkPoint wpnt in GetWorkPoints(def))
            {
                i++;
                bool isOrigin = i <= AppConstants.Limits.OriginPointCount;
                wpnt.Visible = hide ? (isOrigin && keepOrigin) : true;
                if (hide && isOrigin && keepOrigin) originKept++;
                points++;
            }

            foreach (UserCoordinateSystem u in GetUserCoordinateSystems(def))
            {
                u.Visible = !hide;
                ucs++;
            }

            foreach (PlanarSketch s in GetSketches(def))
            {
                s.Visible = !hide;
                sketches++;
            }

            if (def is PartComponentDefinition pd)
            {
                foreach (WorkSurface ws in pd.WorkSurfaces)
                {
                    foreach (SurfaceBody b in ws.SurfaceBodies)
                    {
                        b.Visible = !hide;
                        workSurfaces++;
                    }
                }
            }

            scope.Complete();
            string msg = (hide ? "HideReferenceGeometry" : "ShowReferenceGeometry") +
                ": planes=" + planes + " axes=" + axes + " points=" + points +
                " ucs=" + ucs + " sketches=" + sketches + " worksurfaces=" + workSurfaces +
                " originKept=" + originKept;
            _logger.Info(msg);
            return OperationResult.Ok(msg);
        }
        catch (Exception ex)
        {
            _logger.Error((hide ? "HideReferenceGeometry" : "ShowReferenceGeometry") + " failed", ex);
            return OperationResult.Fail(ex.Message);
        }
    }

    public OperationResult Undo()
    {
        var anchor = AnchorResolver.Resolve(_app);
        var guard = VisibilityGuards.Check(anchor);
        if (!guard.IsOk) return OperationResult.Fail(guard.Message);

        var snapshot = _undoRedo.Undo();
        if (snapshot == null) return OperationResult.Warn("No previous state to undo.");

        try
        {
            using var scope = new InventorOperationScope(_app, anchor!.Document, "Undo Visibility");
            int restored = snapshot.Restore();
            scope.Complete();
            string msg = "Undo: restored=" + restored;
            _logger.Info(msg);
            return OperationResult.Ok(msg);
        }
        catch (Exception ex)
        {
            _logger.Error("Undo failed", ex);
            return OperationResult.Fail(ex.Message);
        }
    }

    public OperationResult Redo()
    {
        var anchor = AnchorResolver.Resolve(_app);
        var guard = VisibilityGuards.Check(anchor);
        if (!guard.IsOk) return OperationResult.Fail(guard.Message);

        var snapshot = _undoRedo.Redo();
        if (snapshot == null) return OperationResult.Warn("No state to redo.");

        try
        {
            using var scope = new InventorOperationScope(_app, anchor!.Document, "Redo Visibility");
            int restored = snapshot.Restore();
            scope.Complete();
            string msg = "Redo: restored=" + restored;
            _logger.Info(msg);
            return OperationResult.Ok(msg);
        }
        catch (Exception ex)
        {
            _logger.Error("Redo failed", ex);
            return OperationResult.Fail(ex.Message);
        }
    }

    public OperationResult RestoreOriginal()
    {
        if (!_originalCaptured) CaptureOriginalState();
        
        var anchor = AnchorResolver.Resolve(_app);
        var guard = VisibilityGuards.Check(anchor);
        if (!guard.IsOk) return OperationResult.Fail(guard.Message);

        if (!_originalSnapshot.HasState) return OperationResult.Warn("No original state available.");

        try
        {
            using var scope = new InventorOperationScope(_app, anchor!.Document, "Restore Original Visibility");
            int restored = _originalSnapshot.Restore();
            scope.Complete();
            string msg = "Restore Original: restored=" + restored;
            _logger.Info(msg);
            return OperationResult.Ok(msg);
        }
        catch (Exception ex)
        {
            _logger.Error("Restore Original failed", ex);
            return OperationResult.Fail(ex.Message);
        }
    }

    private VisibilitySnapshot CaptureCurrentState(ComponentDefinition def)
    {
        var snapshot = new VisibilitySnapshot();
        
        foreach (WorkPlane wp in GetWorkPlanes(def)) snapshot.Record(wp, wp.Visible);
        foreach (WorkAxis wa in GetWorkAxes(def)) snapshot.Record(wa, wa.Visible);
        foreach (WorkPoint wpnt in GetWorkPoints(def)) snapshot.Record(wpnt, wpnt.Visible);
        foreach (UserCoordinateSystem u in GetUserCoordinateSystems(def)) snapshot.Record(u, u.Visible);
        foreach (PlanarSketch s in GetSketches(def)) snapshot.Record(s, s.Visible);
        
        if (def is AssemblyComponentDefinition ad)
        {
            foreach (ComponentOccurrence occ in ad.Occurrences) snapshot.Record(occ, occ.Visible);
        }
        
        return snapshot;
    }

    // Use System.Collections.IEnumerable for COM collections
    private IEnumerable GetWorkPlanes(ComponentDefinition def) => def switch
    {
        AssemblyComponentDefinition ad => ad.WorkPlanes,
        PartComponentDefinition pd => pd.WorkPlanes,
        _ => Array.Empty<object>()
    };

    private IEnumerable GetWorkAxes(ComponentDefinition def) => def switch
    {
        AssemblyComponentDefinition ad => ad.WorkAxes,
        PartComponentDefinition pd => pd.WorkAxes,
        _ => Array.Empty<object>()
    };

    private IEnumerable GetWorkPoints(ComponentDefinition def) => def switch
    {
        AssemblyComponentDefinition ad => ad.WorkPoints,
        PartComponentDefinition pd => pd.WorkPoints,
        _ => Array.Empty<object>()
    };

    private IEnumerable GetUserCoordinateSystems(ComponentDefinition def) => def switch
    {
        AssemblyComponentDefinition ad => ad.UserCoordinateSystems,
        PartComponentDefinition pd => pd.UserCoordinateSystems,
        _ => Array.Empty<object>()
    };

    private IEnumerable GetSketches(ComponentDefinition def) => def switch
    {
        AssemblyComponentDefinition ad => ad.Sketches,
        PartComponentDefinition pd => pd.Sketches,
        _ => Array.Empty<object>()
    };

    // Provera stanja za enabled/disabled logiku
    public bool HasVisibleOrigin(ComponentDefinition def)
    {
        if (def is AssemblyComponentDefinition ad) {
            int i = 0; foreach (WorkPlane wp in ad.WorkPlanes) { i++; if (i <= AppConstants.Limits.OriginPlaneCount && wp.Visible) return true; }
            i = 0; foreach (WorkAxis wa in ad.WorkAxes) { i++; if (i <= AppConstants.Limits.OriginAxisCount && wa.Visible) return true; }
            i = 0; foreach (WorkPoint wpt in ad.WorkPoints) { i++; if (i <= AppConstants.Limits.OriginPointCount && wpt.Visible) return true; }
        } else if (def is PartComponentDefinition pd) {
            int i = 0; foreach (WorkPlane wp in pd.WorkPlanes) { i++; if (i <= AppConstants.Limits.OriginPlaneCount && wp.Visible) return true; }
            i = 0; foreach (WorkAxis wa in pd.WorkAxes) { i++; if (i <= AppConstants.Limits.OriginAxisCount && wa.Visible) return true; }
            i = 0; foreach (WorkPoint wpt in pd.WorkPoints) { i++; if (i <= AppConstants.Limits.OriginPointCount && wpt.Visible) return true; }
        }
        return false;
    }

    public bool HasHiddenOrigin(ComponentDefinition def)
    {
        System.Diagnostics.Debug.WriteLine("HasHiddenOrigin called");
        System.Diagnostics.Debug.WriteLine("HasHiddenOrigin called");
        if (def is AssemblyComponentDefinition ad) {
            System.Diagnostics.Debug.WriteLine("=== HasHiddenOrigin Debug ===");
            int wpIdx = 0;
            foreach (WorkPlane wp in ad.WorkPlanes) { wpIdx++; if (wpIdx <= AppConstants.Limits.OriginPlaneCount) System.Diagnostics.Debug.WriteLine("  Origin WP[" + wpIdx + "]: " + wp.Name + " Visible=" + wp.Visible); }
            int waIdx = 0;
            foreach (WorkAxis wa in ad.WorkAxes) { waIdx++; if (waIdx <= AppConstants.Limits.OriginAxisCount) System.Diagnostics.Debug.WriteLine("  Origin WA[" + waIdx + "]: " + wa.Name + " Visible=" + wa.Visible); }
            int wptIdx = 0;
            foreach (WorkPoint wpt in ad.WorkPoints) { wptIdx++; if (wptIdx <= AppConstants.Limits.OriginPointCount) System.Diagnostics.Debug.WriteLine("  Origin WPT[" + wptIdx + "]: " + wpt.Name + " Visible=" + wpt.Visible); }
            int i = 0; foreach (WorkPlane wp in ad.WorkPlanes) { i++; if (i <= AppConstants.Limits.OriginPlaneCount && !wp.Visible) return true; }
            i = 0; foreach (WorkAxis wa in ad.WorkAxes) { i++; if (i <= AppConstants.Limits.OriginAxisCount && !wa.Visible) return true; }
            i = 0; foreach (WorkPoint wpt in ad.WorkPoints) { i++; if (i <= AppConstants.Limits.OriginPointCount && !wpt.Visible) return true; }
        } else if (def is PartComponentDefinition pd) {
            int i = 0; foreach (WorkPlane wp in pd.WorkPlanes) { i++; if (i <= AppConstants.Limits.OriginPlaneCount && !wp.Visible) return true; }
            i = 0; foreach (WorkAxis wa in pd.WorkAxes) { i++; if (i <= AppConstants.Limits.OriginAxisCount && !wa.Visible) return true; }
            i = 0; foreach (WorkPoint wpt in pd.WorkPoints) { i++; if (i <= AppConstants.Limits.OriginPointCount && !wpt.Visible) return true; }
        }
        return false;
    }

    public bool HasVisibleReference(ComponentDefinition def)
    {
        if (def is AssemblyComponentDefinition ad) {
            foreach (WorkPlane wp in ad.WorkPlanes) if (wp.Visible) return true;
            foreach (WorkAxis wa in ad.WorkAxes) if (wa.Visible) return true;
            foreach (WorkPoint wpt in ad.WorkPoints) if (wpt.Visible) return true;
        } else if (def is PartComponentDefinition pd) {
            foreach (WorkPlane wp in pd.WorkPlanes) if (wp.Visible) return true;
            foreach (WorkAxis wa in pd.WorkAxes) if (wa.Visible) return true;
            foreach (WorkPoint wpt in pd.WorkPoints) if (wpt.Visible) return true;
        }
        return false;
    }

    public bool HasHiddenReference(ComponentDefinition def)
    {
        System.Diagnostics.Debug.WriteLine("HasHiddenReference called");
        System.Diagnostics.Debug.WriteLine("HasHiddenReference called");
        if (def is AssemblyComponentDefinition ad) {
            System.Diagnostics.Debug.WriteLine("=== HasHiddenReference Debug ===");
            System.Diagnostics.Debug.WriteLine("Assembly WorkPlanes count: " + ad.WorkPlanes.Count);
            int wpIdx = 0;
            foreach (WorkPlane wp in ad.WorkPlanes) { wpIdx++; System.Diagnostics.Debug.WriteLine("  WP[" + wpIdx + "]: " + wp.Name + " Visible=" + wp.Visible); }
            int waIdx = 0;
            foreach (WorkAxis wa in ad.WorkAxes) { waIdx++; System.Diagnostics.Debug.WriteLine("  WA[" + waIdx + "]: " + wa.Name + " Visible=" + wa.Visible); }
            int wptIdx = 0;
            foreach (WorkPoint wpt in ad.WorkPoints) { wptIdx++; System.Diagnostics.Debug.WriteLine("  WPT[" + wptIdx + "]: " + wpt.Name + " Visible=" + wpt.Visible); }
            foreach (WorkPlane wp in ad.WorkPlanes) if (!wp.Visible) return true;
            foreach (WorkAxis wa in ad.WorkAxes) if (!wa.Visible) return true;
            foreach (WorkPoint wpt in ad.WorkPoints) if (!wpt.Visible) return true;
        } else if (def is PartComponentDefinition pd) {
            foreach (WorkPlane wp in pd.WorkPlanes) if (!wp.Visible) return true;
            foreach (WorkAxis wa in pd.WorkAxes) if (!wa.Visible) return true;
            foreach (WorkPoint wpt in pd.WorkPoints) if (!wpt.Visible) return true;
        }
        return false;
    }

    public bool HasVisibleByType(ComponentDefinition def, Type type)
    {
        try {
            if (def is AssemblyComponentDefinition ad) {
                if (type == typeof(WorkPlane)) foreach (WorkPlane wp in ad.WorkPlanes) if (wp.Visible) return true;
                else if (type == typeof(WorkAxis)) foreach (WorkAxis wa in ad.WorkAxes) if (wa.Visible) return true;
                else if (type == typeof(WorkPoint)) foreach (WorkPoint wpt in ad.WorkPoints) if (wpt.Visible) return true;
                else if (type == typeof(PlanarSketch)) foreach (PlanarSketch s in ad.Sketches) if (s.Visible) return true;
                else if (type == typeof(ComponentOccurrence)) foreach (ComponentOccurrence o in ad.Occurrences) if (o.Visible) return true;
            } else if (def is PartComponentDefinition pd) {
                if (type == typeof(WorkPlane)) foreach (WorkPlane wp in pd.WorkPlanes) if (wp.Visible) return true;
                else if (type == typeof(WorkAxis)) foreach (WorkAxis wa in pd.WorkAxes) if (wa.Visible) return true;
                else if (type == typeof(WorkPoint)) foreach (WorkPoint wpt in pd.WorkPoints) if (wpt.Visible) return true;
                else if (type == typeof(PlanarSketch)) foreach (PlanarSketch s in pd.Sketches) if (s.Visible) return true;
            }
        } catch {}
        return false;
    }

    public bool HasHiddenByType(ComponentDefinition def, Type type)
    {
        try {
            if (def is AssemblyComponentDefinition ad) {
                if (type == typeof(WorkPlane)) foreach (WorkPlane wp in ad.WorkPlanes) if (!wp.Visible) return true;
                else if (type == typeof(WorkAxis)) foreach (WorkAxis wa in ad.WorkAxes) if (!wa.Visible) return true;
                else if (type == typeof(WorkPoint)) foreach (WorkPoint wpt in ad.WorkPoints) if (!wpt.Visible) return true;
                else if (type == typeof(PlanarSketch)) foreach (PlanarSketch s in ad.Sketches) if (!s.Visible) return true;
                else if (type == typeof(ComponentOccurrence)) foreach (ComponentOccurrence o in ad.Occurrences) if (!o.Visible) return true;
            } else if (def is PartComponentDefinition pd) {
                if (type == typeof(WorkPlane)) foreach (WorkPlane wp in pd.WorkPlanes) if (!wp.Visible) return true;
                else if (type == typeof(WorkAxis)) foreach (WorkAxis wa in pd.WorkAxes) if (!wa.Visible) return true;
                else if (type == typeof(WorkPoint)) foreach (WorkPoint wpt in pd.WorkPoints) if (!wpt.Visible) return true;
                else if (type == typeof(PlanarSketch)) foreach (PlanarSketch s in pd.Sketches) if (!s.Visible) return true;
            }
        } catch {}
        return false;
    }

    public bool HasOriginalState()
    {
        try {
            // Proveri da li postoji sačuvano originalno stanje
            // Obično se čuva u dictionary ili listi originalnih stanja
            var field = this.GetType().GetField("_originalStates", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
            if (field != null) {
                var value = field.GetValue(this);
                if (value is System.Collections.IDictionary dict) return dict.Count > 0;
                if (value is System.Collections.IList list) return list.Count > 0;
            }
            // Alternativa: proveri _originalVisibility ili slično polje
            var field2 = this.GetType().GetField("_originalVisibility", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
            if (field2 != null) {
                var value = field2.GetValue(this);
                if (value != null) return true;
            }
        } catch {}
        return false;
    }}





