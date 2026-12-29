using System;
using System.Collections;
using System.Collections.Generic;
using System.Dynamic;
using System.Reflection;
using System.Threading;
using System.Threading.Tasks;
using Inventor;
using InventorExport.AddIn;
using InventorExport.Engines;
using Xunit;

namespace InventorExport.UI.Tests;

/// <summary>
/// Exercises the dynamic Inventor API boundaries with ExpandoObject fakes. No
/// Inventor process, COM host or licensed workstation is required.
/// </summary>
[Collection("InventorThreadGuard")]
public sealed class InventorApiContractTests
{
    [Fact]
    public void GetDocumentFolderHandlesInventorPathAndMissingApi()
    {
        dynamic document = NewPart(@"C:\src\sheet.ipt");

        Assert.Equal(@"C:\src", InventorCollectorHelpers.GetDocumentFolder(document));
        Assert.Equal(string.Empty, InventorCollectorHelpers.GetDocumentFolder(NewDynamicObject()));
    }

    [Fact]
    public void SheetMetalDetectionUsesDefinitionThenSubtypeFallback()
    {
        dynamic byDefinition = NewPart(@"C:\src\sheet.ipt");
        dynamic bySubtype = NewPart(@"C:\src\sheet.ipt");
        bySubtype.ComponentDefinition = null;
        bySubtype.SubType = "{9C464203-9BAE-11D3-8BAD-0060B0CE6BB4}";

        Assert.True(InventorCollectorHelpers.IsSheetMetalDocument(byDefinition));
        Assert.True(InventorCollectorHelpers.IsSheetMetalDocument(bySubtype));
        Assert.False(InventorCollectorHelpers.IsSheetMetalDocument(NewDynamicObject()));
    }

    [Fact]
    public void ReadDocumentKindMapsInventorEnums()
    {
        dynamic part = NewPart(@"C:\src\part.ipt");
        dynamic assembly = NewDynamicObject();
        assembly.DocumentType = DocumentTypeEnum.kAssemblyDocumentObject;
        dynamic drawing = NewDynamicObject();
        drawing.DocumentType = DocumentTypeEnum.kDrawingDocumentObject;

        Assert.Equal(InventorDocumentKind.Part, InventorCollectorHelpers.ReadDocumentKind(part));
        Assert.Equal(InventorDocumentKind.Assembly, InventorCollectorHelpers.ReadDocumentKind(assembly));
        Assert.Equal(InventorDocumentKind.Drawing, InventorCollectorHelpers.ReadDocumentKind(drawing));
        Assert.Equal(InventorDocumentKind.Unknown, InventorCollectorHelpers.ReadDocumentKind(NewDynamicObject()));
    }

    [Fact]
    public void FindOpenDocumentIsCaseInsensitiveAndSkipsUnreadableDocuments()
    {
        dynamic expected = NewPart(@"C:\src\part.ipt");
        dynamic application = NewApplication(new object(), expected);

        Assert.Same(expected, InventorCollectorHelpers.FindOpenDocument(application, @"c:\SRC\PART.IPT"));
        Assert.Null(InventorCollectorHelpers.FindOpenDocument(application, @"C:\src\missing.ipt"));
    }

    [Fact]
    public void PropertySetNameUsesFallbacks()
    {
        dynamic byName = NewDynamicObject();
        byName.Name = "Design";
        dynamic byDisplayName = NewDynamicObject();
        byDisplayName.DisplayName = "Display";
        dynamic byInternalName = NewDynamicObject();
        byInternalName.InternalName = "Internal";

        Assert.Equal("Design", InventorCollectorHelpers.ReadPropertySetName(byName));
        Assert.Equal("Display", InventorCollectorHelpers.ReadPropertySetName(byDisplayName));
        Assert.Equal("Internal", InventorCollectorHelpers.ReadPropertySetName(byInternalName));
        Assert.Equal(string.Empty, InventorCollectorHelpers.ReadPropertySetName(NewDynamicObject()));
    }

    [Fact]
    public void UserDefinedPropertySetRecognizesAllSupportedSignals()
    {
        dynamic byDisplayName = NewDynamicObject();
        byDisplayName.DisplayName = "USER DEFINED";
        dynamic byInternalName = NewDynamicObject();
        byInternalName.InternalName = "user defined";
        dynamic ordinary = NewDynamicObject();
        ordinary.Name = "Design";

        Assert.True(InventorCollectorHelpers.IsUserDefinedPropertySet(NewDynamicObject(), "User Defined Properties"));
        Assert.True(InventorCollectorHelpers.IsUserDefinedPropertySet(byDisplayName, "Other"));
        Assert.True(InventorCollectorHelpers.IsUserDefinedPropertySet(byInternalName, "Other"));
        Assert.False(InventorCollectorHelpers.IsUserDefinedPropertySet(ordinary, "Design"));
    }

    [Fact]
    public void CollectorBuildsSheetMetalCandidateFromFakeInventorDocument()
    {
        dynamic part = NewPart(@"C:\src\sheet.ipt");
        dynamic application = NewApplication(part);

        var result = RunSta(() =>
        {
            var collector = new InventorDocumentCollector(application);
            return collector.CollectDocumentByPath(@"c:\SRC\SHEET.IPT", new CandidateCollectionOptions());
        });

        var candidate = Assert.Single(result.Candidates);
        Assert.Equal(@"C:\src\sheet.ipt", candidate.FullPath);
        Assert.Equal(1, candidate.Qty);
        Assert.Empty(result.Issues);
    }

    [Fact]
    public void CollectorSmartReportsDocumentThatDisappearsAfterDecision()
    {
        dynamic part = NewPart(@"C:\src\part.ipt");
        part.DisplayName = "part";
        dynamic application = NewDynamicObject();
        application.ActiveDocument = part;
        application.Documents = new DisappearingDocuments(part);

        var result = RunSta(() =>
        {
            var collector = new InventorDocumentCollector(application);
            return collector.CollectSmart(new CandidateCollectionOptions());
        });

        Assert.Empty(result.Candidates);
        var issue = Assert.Single(result.Issues);
        Assert.Equal(@"C:\src\part.ipt", issue.Path);
        Assert.Contains("no longer open", issue.Message, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public void CollectorBuildsDrawingCandidateWithActiveSheetMetadataAndNamingParity()
    {
        dynamic drawing = NewDrawing(@"C:\src\drawing.idw");
        dynamic application = NewApplication(drawing);

        var result = RunSta(() =>
        {
            var collector = new InventorDocumentCollector(application);
            return collector.CollectDocumentByPath(@"c:\SRC\DRAWING.IDW", new CandidateCollectionOptions());
        });

        var candidate = Assert.Single(result.Candidates);
        Assert.Equal(InventorDocumentKind.Drawing, candidate.Kind);
        Assert.False(candidate.IsSheetMetal);
        Assert.Equal("A2", candidate.SheetNumber);
        Assert.Equal("Layout", candidate.SheetName);
        Assert.Empty(result.Issues);

        var output = System.IO.Path.Combine(System.IO.Path.GetTempPath(), "ExpertExport-DrawingNaming-" + Guid.NewGuid().ToString("N"));
        var naming = new NamingPreviewService().Build(output, "{sheet:Number}_{sheet:Name}",
            CollisionMode.Version, new[] { candidate }, null, ExportFormat.Pdf);
        Assert.Equal(System.IO.Path.Combine(output, "A2_Layout.pdf"), Assert.Single(naming).OutputPath);
    }

    [Fact]
    public void CollectorFallsBackToFirstDrawingSheetWhenActiveSheetIsMissing()
    {
        dynamic drawing = NewDrawing(@"C:\src\drawing.idw");
        drawing.ActiveSheet = null;
        dynamic application = NewApplication(drawing);

        var result = RunSta(() =>
        {
            var collector = new InventorDocumentCollector(application);
            return collector.CollectDocumentByPath(@"C:\src\drawing.idw", new CandidateCollectionOptions());
        });

        var candidate = Assert.Single(result.Candidates);
        Assert.Equal("A2", candidate.SheetNumber);
        Assert.Equal("Layout", candidate.SheetName);
    }

    [Fact]
    public void CollectorBuildsPresentationCandidateWithoutSheetMetadata()
    {
        dynamic presentation = NewPresentation(@"C:\src\presentation.ipn");
        dynamic application = NewApplication(presentation);

        var result = RunSta(() =>
        {
            var collector = new InventorDocumentCollector(application);
            return collector.CollectDocumentByPath(@"C:\src\presentation.ipn", new CandidateCollectionOptions());
        });

        var candidate = Assert.Single(result.Candidates);
        Assert.Equal(InventorDocumentKind.Presentation, candidate.Kind);
        Assert.False(candidate.IsSheetMetal);
        Assert.Equal(string.Empty, candidate.SheetNumber);
        Assert.Equal(string.Empty, candidate.SheetName);
        Assert.Empty(result.Issues);
    }

    [Fact]
    public async Task FormatEngineRejectsInvalidRequestsWithoutCallingInventor()
    {
        var engine = new FormatExportEngine(NewApplication());

        var missing = await engine.ExportAsync(null!, CancellationToken.None);
        var invalidStl = await engine.ExportAsync(new ExportRequest { Format = ExportFormat.Stl }, CancellationToken.None);

        Assert.Equal("E_ARGUMENT", missing.ErrorCode);
        Assert.Equal("E_SOURCE_MISSING", invalidStl.ErrorCode);
    }

    private sealed class DisappearingDocuments : IEnumerable
    {
        private readonly object _document;
        private int _enumerationCount;

        public DisappearingDocuments(object document) => _document = document;

        public IEnumerator GetEnumerator()
        {
            if (Interlocked.Increment(ref _enumerationCount) > 1)
                return Array.Empty<object>().GetEnumerator();
            return new[] { _document }.GetEnumerator();
        }
    }

    private static dynamic NewDynamicObject()
    {
        dynamic value = new ExpandoObject();
        return value;
    }

    private static dynamic NewApplication(params object[] documents)
    {
        dynamic application = NewDynamicObject();
        application.Documents = documents;
        return application;
    }

    private static dynamic NewDrawing(string fullFileName)
    {
        dynamic sheet = NewDynamicObject();
        sheet.Number = "A2";
        sheet.Name = "Layout";

        dynamic drawing = NewDynamicObject();
        drawing.FullFileName = fullFileName;
        drawing.Dirty = false;
        drawing.DocumentType = DocumentTypeEnum.kDrawingDocumentObject;
        drawing.ModelStateName = string.Empty;
        drawing.PropertySets = Array.Empty<object>();
        drawing.ActiveSheet = sheet;
        drawing.Sheets = new object[] { sheet };
        return drawing;
    }

    private static dynamic NewPresentation(string fullFileName)
    {
        dynamic presentation = NewDynamicObject();
        presentation.FullFileName = fullFileName;
        presentation.Dirty = false;
        presentation.DocumentType = DocumentTypeEnum.kPresentationDocumentObject;
        presentation.ModelStateName = string.Empty;
        presentation.PropertySets = Array.Empty<object>();
        return presentation;
    }

    private static dynamic NewPart(string fullFileName)
    {
        dynamic definition = NewDynamicObject();
        definition.Type = ObjectTypeEnum.kSheetMetalComponentDefinitionObject;
        dynamic thickness = NewDynamicObject();
        thickness.Value = 2.0;
        definition.Thickness = thickness;

        dynamic part = NewDynamicObject();
        part.FullFileName = fullFileName;
        part.Dirty = false;
        part.DocumentType = DocumentTypeEnum.kPartDocumentObject;
        part.ComponentDefinition = definition;
        part.SubType = string.Empty;
        part.ModelStateName = string.Empty;
        part.PropertySets = Array.Empty<object>();
        return part;
    }

    private static T RunSta<T>(Func<T> action)
    {
        typeof(InventorThreadGuard).GetField("_ownerThreadId", BindingFlags.Static | BindingFlags.NonPublic)?.SetValue(null, null);
        T result = default!;
        Exception? failure = null;
        var thread = new Thread(() =>
        {
            try { result = action(); }
            catch (Exception ex) { failure = ex; }
        });
        thread.SetApartmentState(ApartmentState.STA);
        thread.Start();
        thread.Join();
        if (failure is not null) throw new InvalidOperationException("STA contract test failed.", failure);
        return result;
    }
}
