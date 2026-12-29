using System;
using System.Collections.Generic;
using System.Drawing;
using System.Reflection;
using System.Windows.Forms;
using Inventor;
using InventorAddins.Core.Config;
using InventorAddins.Core.Constants;
using InventorAddins.Core.Interop;
using InventorAddins.Core.Logger;
using SmartVisibility.Internal.Services;

namespace SmartVisibility.Internal.Commands;

public class VisibilityCommands : IDisposable
{
    private readonly Inventor.Application _app;
    private readonly ISmartLogger _logger;
    private readonly VisibilityService _service;

    private ButtonDefinition _btnShowAll, _btnHideAll, _btnHideOthers;
    private ButtonDefinition _btnHideRefAll, _btnShowRefAll, _btnHideOrigin, _btnShowOrigin;
    private ButtonDefinition _btnUndo, _btnRedo, _btnRestoreOriginal;
    
    private bool _disposed;

    public VisibilityCommands(Inventor.Application app, ISmartLogger logger)
    {
        _app = app; _logger = logger;
        _service = new VisibilityService(_app, _logger);
        CreateButtonDefinitions();
        LoadAndApplyIcons();
        HookMarkingMenus();
    }

    public void CreateRibbonUI() { }

    private void CreateButtonDefinitions()
    {
        var cd = _app.CommandManager.ControlDefinitions;
        
        // Lokalne komande
        _btnShowAll = cd.AddButtonDefinition("Show All", "{A1B2C3D4-1111-2222-3333-444444444441}", CommandTypesEnum.kShapeEditCmdType);
        _btnShowAll.OnExecute += ctx => ExecutePerTypeAction("ShowAll");
        _btnHideAll = cd.AddButtonDefinition("Hide All", "{A1B2C3D4-1111-2222-3333-444444444442}", CommandTypesEnum.kShapeEditCmdType);
        _btnHideAll.OnExecute += ctx => ExecutePerTypeAction("HideAll");
        _btnHideOthers = cd.AddButtonDefinition("Hide Others", "{A1B2C3D4-1111-2222-3333-444444444443}", CommandTypesEnum.kShapeEditCmdType);
        _btnHideOthers.OnExecute += ctx => ExecutePerTypeAction("HideOthers");

        // Globalne Reference komande
        _btnHideRefAll = cd.AddButtonDefinition("Hide Reference All", "{B1B2C3D4-1111-2222-3333-444444444441}", CommandTypesEnum.kShapeEditCmdType);
        _btnHideRefAll.OnExecute += ctx => ExecuteGlobalAction("HideRefAll");
        _btnShowRefAll = cd.AddButtonDefinition("Show Reference All", "{B1B2C3D4-1111-2222-3333-444444444442}", CommandTypesEnum.kShapeEditCmdType);
        _btnShowRefAll.OnExecute += ctx => ExecuteGlobalAction("ShowRefAll");
        _btnHideOrigin = cd.AddButtonDefinition("Hide Origin", "{B1B2C3D4-1111-2222-3333-444444444443}", CommandTypesEnum.kShapeEditCmdType);
        _btnHideOrigin.OnExecute += ctx => ExecuteGlobalAction("HideOrigin");
        _btnShowOrigin = cd.AddButtonDefinition("Show Origin", "{B1B2C3D4-1111-2222-3333-444444444444}", CommandTypesEnum.kShapeEditCmdType);
        _btnShowOrigin.OnExecute += ctx => ExecuteGlobalAction("ShowOrigin");

        // Istorija
        _btnUndo = cd.AddButtonDefinition("Undo Visibility", "{C8D9E0F1-A2B3-4567-2345-678901234568}", CommandTypesEnum.kShapeEditCmdType);
        _btnUndo.OnExecute += ctx => ExecuteWithMasterGuard(() => _service.Undo());
        _btnRedo = cd.AddButtonDefinition("Redo Visibility", "{C8D9E0F1-A2B3-4567-2345-678901234569}", CommandTypesEnum.kShapeEditCmdType);
        _btnRedo.OnExecute += ctx => ExecuteWithMasterGuard(() => _service.Redo());
        _btnRestoreOriginal = cd.AddButtonDefinition("Restore Original", "{C8D9E0F1-A2B3-4567-2345-678901234570}", CommandTypesEnum.kShapeEditCmdType);
        _btnRestoreOriginal.OnExecute += ctx => ExecuteWithMasterGuard(() => _service.RestoreOriginal());
    }

    private void LoadAndApplyIcons()
    {
        var asm = Assembly.GetExecutingAssembly();
        var names = asm.GetManifestResourceNames();
        ApplyIcon(_btnShowAll, names, asm, "ShowAll");
        ApplyIcon(_btnHideAll, names, asm, "HideAll");
        ApplyIcon(_btnHideOthers, names, asm, "HideOthers");
        ApplyIcon(_btnHideRefAll, names, asm, "HideRef");
        ApplyIcon(_btnShowRefAll, names, asm, "ShowRef");
        ApplyIcon(_btnHideOrigin, names, asm, "HideOrigin");
        ApplyIcon(_btnShowOrigin, names, asm, "ShowOrigin");
        ApplyIcon(_btnUndo, names, asm, "Undo");
        ApplyIcon(_btnRedo, names, asm, "Redo");
        ApplyIcon(_btnRestoreOriginal, names, asm, "RestoreOriginal");
    }

    private void ApplyIcon(ButtonDefinition btn, string[] names, Assembly asm, string iconName)
    {
        var stdRes = Array.Find(names, r => r.EndsWith($"{iconName}_16x16.png"));
        var lrgRes = Array.Find(names, r => r.EndsWith($"{iconName}_32x32.png"));
        if (stdRes != null) { using (var stream = asm.GetManifestResourceStream(stdRes)) using (var src = new Bitmap(stream)) { try { btn.StandardIcon = IconHelper.ConvertImageToPictureDisp(src); } catch { } } }
        if (lrgRes != null) { using (var stream = asm.GetManifestResourceStream(lrgRes)) using (var src = new Bitmap(stream)) { try { btn.LargeIcon = IconHelper.ConvertImageToPictureDisp(src); } catch { } } }
    }

    private void HookMarkingMenus() { _app.CommandManager.UserInputEvents.OnLinearMarkingMenu += OnLinear; _app.CommandManager.UserInputEvents.OnRadialMarkingMenu += OnRadial; }
    private void OnLinear(ObjectsEnumerator sel, SelectionDeviceEnum dev, object menu, NameValueMap info) => Inject(sel, menu);
    private void OnRadial(ObjectsEnumerator sel, SelectionDeviceEnum dev, object menu, NameValueMap info) => Inject(sel, menu);

    private void Inject(ObjectsEnumerator sel, object menuObj)
{
    try
    {
        _btnUndo.Enabled = _service.CanUndo;
        _btnRedo.Enabled = _service.CanRedo;
            _btnRestoreOriginal.Enabled = _service.HasOriginalState();
        
        // Proveri stanje za enabled/disabled logiku
        var anchor = AnchorResolver.Resolve(_app);
        if (anchor != null)
        {
            var def = anchor.Definition;
            
            // Origin komande
                        bool hasHidOrigin = _service.HasHiddenOrigin(def);
            System.Diagnostics.Debug.WriteLine("HasHiddenOrigin: " + hasHidOrigin);
            _btnShowOrigin.Enabled = hasHidOrigin;
            
            // Reference komande
                        bool hasHidRef = _service.HasHiddenReference(def);
            System.Diagnostics.Debug.WriteLine("HasHiddenReference: " + hasHidRef);
            _btnShowRefAll.Enabled = hasHidRef;
            
            // Lokalne komande (ako je selektovan objekat)
            if (sel != null && sel.Count > 0)
            {
                var first = sel[1];
                Type selType = null;
                
                if (first is WorkPlane) selType = typeof(WorkPlane);
                else if (first is WorkAxis) selType = typeof(WorkAxis);
                else if (first is WorkPoint) selType = typeof(WorkPoint);
                else if (first is PlanarSketch) selType = typeof(PlanarSketch);
                else if (first is ComponentOccurrence) selType = typeof(ComponentOccurrence);
                
                if (selType != null)
                {
                    _btnShowAll.Enabled = _service.HasHiddenByType(def, selType);
                    _btnHideAll.Enabled = _service.HasVisibleByType(def, selType);
                    _btnHideOthers.Enabled = true; // Uvek aktivna
                }
                else
                {
                    _btnShowAll.Enabled = false;
                    _btnHideAll.Enabled = false;
                    _btnHideOthers.Enabled = false;
                }
            }
            else
            {
                _btnShowAll.Enabled = false;
                _btnHideAll.Enabled = false;
                _btnHideOthers.Enabled = false;
            }
        }
        else
        {
            _btnHideOrigin.Enabled = false;
            _btnShowOrigin.Enabled = false;
            _btnHideRefAll.Enabled = false;
            _btnShowRefAll.Enabled = false;
            _btnShowAll.Enabled = false;
            _btnHideAll.Enabled = false;
            _btnHideOthers.Enabled = false;
        }
        
        dynamic menu = menuObj;
        menu.AddSeparator();

        if (sel != null && sel.Count > 0)
        {
            var first = sel[1];
            bool isRefGeo = first is WorkPlane || first is WorkAxis || first is WorkPoint;
            bool isOtherSupported = first is PlanarSketch || first is Sketch3D || first is UserCoordinateSystem || first is SurfaceBody || first is Face || first is ComponentOccurrence || first.GetType().Name.Contains("Proxy");

            if (isRefGeo || isOtherSupported)
            {
                menu.AddButton(_btnShowAll);
                menu.AddButton(_btnHideAll);
                menu.AddButton(_btnHideOthers);
                menu.AddSeparator();
            }
        }

        menu.AddButton(_btnHideRefAll);
        menu.AddButton(_btnShowRefAll);
        menu.AddButton(_btnHideOrigin);
        menu.AddButton(_btnShowOrigin);
        menu.AddSeparator();
        menu.AddButton(_btnUndo);
        menu.AddButton(_btnRedo);
        menu.AddButton(_btnRestoreOriginal);
    }
    catch (Exception ex) 
    { 
        _logger.Error($"Inject failed: {ex.Message}");
    }
}

    private void ExecutePerTypeAction(string action)
    {
        var anchor = AnchorResolver.Resolve(_app); if (anchor == null) return;
        var ss = _app.ActiveDocument?.SelectSet; if (ss == null || ss.Count == 0) return;
        var first = ss[1]; var def = anchor.Definition;
        try
        {
            _service.CaptureStateBeforeMutation();
            using var scope = new InventorOperationScope(_app, anchor.Document, $"PerType_{action}");
            
            if (first is WorkPlane wp) DoPlanes(action, def, wp);
            else if (first is WorkAxis wa) DoAxes(action, def, wa);
            else if (first is WorkPoint pt) DoPoints(action, def, pt);
            else if (first is PlanarSketch sk) DoSketches(action, def, sk);
            else if (first is Sketch3D sk3) DoSketches3D(action, def, sk3);
            else if (first is UserCoordinateSystem uc) DoUcs(action, def, uc);
            else if (first is ComponentOccurrence occ) DoOccurrences(action, def, occ);
            else if (first is SurfaceBody sb && sb.IsSolid) DoSolids(action, def, sb);
            else if (first is SurfaceBody sb2) DoSurfaces(action, def, sb2);
            else if (first is Face f) DoSurfaces(action, def, f.SurfaceBody);
            else if (first.GetType().Name.Contains("Proxy")) { var nativeObj = first.GetType().GetProperty("NativeObject")?.GetValue(first); if (nativeObj is SurfaceBody proxySb && proxySb.IsSolid) DoSolids(action, def, proxySb); else if (nativeObj is SurfaceBody proxySb2) DoSurfaces(action, def, proxySb2); else if (nativeObj is Face proxyFace) DoSurfaces(action, def, proxyFace.SurfaceBody); }
            
            scope.Complete();
        }
        catch (Exception ex) { _logger.Error($"PerType {action} failed: {ex.Message}"); }
    }

    private void ExecuteGlobalAction(string action)
    {
        var anchor = AnchorResolver.Resolve(_app); if (anchor == null) return;
        try
        {
            _service.CaptureStateBeforeMutation();
            using var scope = new InventorOperationScope(_app, anchor.Document, $"Global_{action}");
            
            var def = anchor.Definition;

            if (def is AssemblyComponentDefinition ad) {
                int i = 0; foreach (WorkPlane w in ad.WorkPlanes) { i++; AppWP(action, w, i <= AppConstants.Limits.OriginPlaneCount); }
                i = 0; foreach (WorkAxis w in ad.WorkAxes) { i++; AppWA(action, w, i <= AppConstants.Limits.OriginAxisCount); }
                i = 0; foreach (WorkPoint w in ad.WorkPoints) { i++; AppWPT(action, w, i <= AppConstants.Limits.OriginPointCount); }
            } else if (def is PartComponentDefinition pd) {
                int i = 0; foreach (WorkPlane w in pd.WorkPlanes) { i++; AppWP(action, w, i <= AppConstants.Limits.OriginPlaneCount); }
                i = 0; foreach (WorkAxis w in pd.WorkAxes) { i++; AppWA(action, w, i <= AppConstants.Limits.OriginAxisCount); }
                i = 0; foreach (WorkPoint w in pd.WorkPoints) { i++; AppWPT(action, w, i <= AppConstants.Limits.OriginPointCount); }
            }
            scope.Complete();
        }
        catch (Exception ex) { _logger.Error($"Global {action} failed: {ex.Message}"); }
    }

    private void DoPlanes(string a, ComponentDefinition d, WorkPlane sel) { int i = 0; if (d is AssemblyComponentDefinition ad) { foreach (WorkPlane w in ad.WorkPlanes) { i++; AppWP(a, w, i <= AppConstants.Limits.OriginPlaneCount, sel); } } else if (d is PartComponentDefinition pd) { foreach (WorkPlane w in pd.WorkPlanes) { i++; AppWP(a, w, i <= AppConstants.Limits.OriginPlaneCount, sel); } } }
    private void AppWP(string a, WorkPlane w, bool o, WorkPlane s = null) { if (a == "ShowAll") w.Visible = true; else if (a == "HideAll") w.Visible = false; else if (a == "HideOthers") { if (o) w.Visible = true; else w.Visible = ReferenceEquals(w, s); } }
    private void AppWP(string a, WorkPlane w, bool o) { if (a == "HideRefAll") w.Visible = false; else if (a == "ShowRefAll") w.Visible = true; else if (a == "HideOrigin") { if (o) w.Visible = false; } else if (a == "ShowOrigin") { if (o) w.Visible = true; } }

    private void DoAxes(string a, ComponentDefinition d, WorkAxis sel) { int i = 0; if (d is AssemblyComponentDefinition ad) { foreach (WorkAxis w in ad.WorkAxes) { i++; AppWA(a, w, i <= AppConstants.Limits.OriginAxisCount, sel); } } else if (d is PartComponentDefinition pd) { foreach (WorkAxis w in pd.WorkAxes) { i++; AppWA(a, w, i <= AppConstants.Limits.OriginAxisCount, sel); } } }
    private void AppWA(string a, WorkAxis w, bool o, WorkAxis s = null) { if (a == "ShowAll") w.Visible = true; else if (a == "HideAll") w.Visible = false; else if (a == "HideOthers") { if (o) w.Visible = true; else w.Visible = ReferenceEquals(w, s); } }
    private void AppWA(string a, WorkAxis w, bool o) { if (a == "HideRefAll") w.Visible = false; else if (a == "ShowRefAll") w.Visible = true; else if (a == "HideOrigin") { if (o) w.Visible = false; } else if (a == "ShowOrigin") { if (o) w.Visible = true; } }

    private void DoPoints(string a, ComponentDefinition d, WorkPoint sel) { int i = 0; if (d is AssemblyComponentDefinition ad) { foreach (WorkPoint w in ad.WorkPoints) { i++; AppWPT(a, w, i <= AppConstants.Limits.OriginPointCount, sel); } } else if (d is PartComponentDefinition pd) { foreach (WorkPoint w in pd.WorkPoints) { i++; AppWPT(a, w, i <= AppConstants.Limits.OriginPointCount, sel); } } }
    private void AppWPT(string a, WorkPoint w, bool o, WorkPoint s = null) { if (a == "ShowAll") w.Visible = true; else if (a == "HideAll") w.Visible = false; else if (a == "HideOthers") { if (o) w.Visible = true; else w.Visible = ReferenceEquals(w, s); } }
    private void AppWPT(string a, WorkPoint w, bool o) { if (a == "HideRefAll") w.Visible = false; else if (a == "ShowRefAll") w.Visible = true; else if (a == "HideOrigin") { if (o) w.Visible = false; } else if (a == "ShowOrigin") { if (o) w.Visible = true; } }

    private void DoSketches(string a, ComponentDefinition d, PlanarSketch sel) { if (d is AssemblyComponentDefinition ad) { foreach (PlanarSketch s in ad.Sketches) AppSK(a, s, sel); } else if (d is PartComponentDefinition pd) { foreach (PlanarSketch s in pd.Sketches) AppSK(a, s, sel); } }
    private void AppSK(string a, PlanarSketch s, PlanarSketch sel) { if (a == "ShowAll") s.Visible = true; else if (a == "HideAll") s.Visible = false; else if (a == "HideOthers") s.Visible = ReferenceEquals(s, sel); }

    private void DoSketches3D(string a, ComponentDefinition d, Sketch3D sel) { if (d is AssemblyComponentDefinition ad) { foreach (ComponentOccurrence occ in ad.Occurrences) { if (occ.Definition is PartComponentDefinition pd) { foreach (Sketch3D s in pd.Sketches3D) AppSK3(a, s, sel); } } } else if (d is PartComponentDefinition pd) { foreach (Sketch3D s in pd.Sketches3D) AppSK3(a, s, sel); } }
    private void AppSK3(string a, Sketch3D s, Sketch3D sel) { if (a == "ShowAll") s.Visible = true; else if (a == "HideAll") s.Visible = false; else if (a == "HideOthers") s.Visible = ReferenceEquals(s, sel); }

    private void DoUcs(string a, ComponentDefinition d, UserCoordinateSystem sel) { if (d is AssemblyComponentDefinition ad) { foreach (UserCoordinateSystem u in ad.UserCoordinateSystems) AppUCS(a, u, sel); } else if (d is PartComponentDefinition pd) { foreach (UserCoordinateSystem u in pd.UserCoordinateSystems) AppUCS(a, u, sel); } }
    private void AppUCS(string a, UserCoordinateSystem u, UserCoordinateSystem sel) { if (a == "ShowAll") u.Visible = true; else if (a == "HideAll") u.Visible = false; else if (a == "HideOthers") u.Visible = ReferenceEquals(u, sel); }

    private void DoOccurrences(string a, ComponentDefinition d, ComponentOccurrence sel) { if (d is AssemblyComponentDefinition ad) { foreach (ComponentOccurrence occ in ad.Occurrences) AppOCC(a, occ, sel); } }
    private void AppOCC(string a, ComponentOccurrence occ, ComponentOccurrence sel) { if (a == "ShowAll") occ.Visible = true; else if (a == "HideAll") occ.Visible = false; else if (a == "HideOthers") occ.Visible = ReferenceEquals(occ, sel); }

    private void DoSurfaces(string a, ComponentDefinition d, SurfaceBody sel) { if (d is AssemblyComponentDefinition ad) { foreach (ComponentOccurrence occ in ad.Occurrences) { foreach (SurfaceBody s in occ.SurfaceBodies) { if (!s.IsSolid) AppSURF(a, s, sel); } } } else if (d is PartComponentDefinition pd) { foreach (SurfaceBody s in pd.SurfaceBodies) { if (!s.IsSolid) AppSURF(a, s, sel); } } }
    private void AppSURF(string a, SurfaceBody s, SurfaceBody sel) { if (a == "ShowAll") s.Visible = true; else if (a == "HideAll") s.Visible = false; else if (a == "HideOthers") s.Visible = ReferenceEquals(s, sel); }

    private void DoSolids(string a, ComponentDefinition d, SurfaceBody sel) { if (d is AssemblyComponentDefinition ad) { foreach (ComponentOccurrence occ in ad.Occurrences) { foreach (SurfaceBody s in occ.SurfaceBodies) { if (s.IsSolid) AppSOLID(a, s, sel); } } } else if (d is PartComponentDefinition pd) { foreach (SurfaceBody s in pd.SurfaceBodies) { if (s.IsSolid) AppSOLID(a, s, sel); } } }
    private void AppSOLID(string a, SurfaceBody s, SurfaceBody sel) { if (a == "ShowAll") s.Visible = true; else if (a == "HideAll") s.Visible = false; else if (a == "HideOthers") s.Visible = ReferenceEquals(s, sel); }

    private void ExecuteWithMasterGuard(Func<OperationResult> action) { if (_service.NeedsMasterConfirmation()) { var ans = MessageBox.Show("Active view representation is Master. Changes affect all views/drawings using it. Continue?", "Smart Visibility", MessageBoxButtons.YesNo, MessageBoxIcon.Warning); if (ans != DialogResult.Yes) return; _service.ConfirmMasterForSession(); } var r = action(); if (r.Status == OperationStatus.Warning) _logger.Warning(r.Message); else if (r.Status == OperationStatus.Error) _logger.Error(r.Message); }

    public void Dispose() { if (!_disposed) { _app.CommandManager.UserInputEvents.OnLinearMarkingMenu -= OnLinear; _app.CommandManager.UserInputEvents.OnRadialMarkingMenu -= OnRadial; _disposed = true; } }
}









