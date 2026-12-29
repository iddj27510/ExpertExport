using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using InventorExport.Engines;
using Xunit;

namespace InventorExport.Engines.Tests;

public sealed class StepFileVerifierTests
{
    [Fact]
    public async Task AcceptsCompleteAp214GeometryEnvelope()
    {
        var path = Path.Combine(Path.GetTempPath(), "ExpertExport_" + Guid.NewGuid().ToString("N") + ".step");
        try
        {
            File.WriteAllText(path, ValidStep);
            var result = await new ExportFileVerifier().VerifyAsync(path, ExportFormat.Step, CancellationToken.None);
            Assert.True(result.Success, result.ErrorMessage);
        }
        finally
        {
            File.Delete(path);
        }
    }

    [Fact]
    public async Task RejectsHeaderOnlyStep()
    {
        var path = Path.Combine(Path.GetTempPath(), "ExpertExport_" + Guid.NewGuid().ToString("N") + ".step");
        try
        {
            File.WriteAllText(path, "ISO-10303-21;\nHEADER;\nENDSEC;\nDATA;\nENDSEC;\nEND-ISO-10303-21;\n");
            var result = await new ExportFileVerifier().VerifyAsync(path, ExportFormat.Step, CancellationToken.None);
            Assert.False(result.Success);
            Assert.Equal("E_VERIFY_STEP", result.ErrorCode);
        }
        finally
        {
            File.Delete(path);
        }
    }

    [Fact]
    public async Task RejectsNonFiniteStepCoordinates()
    {
        var path = Path.Combine(Path.GetTempPath(), "ExpertExport_" + Guid.NewGuid().ToString("N") + ".step");
        try
        {
            File.WriteAllText(path, ValidStep.Replace("(10,0,0)", "(NaN,0,0)"));
            var result = await new ExportFileVerifier().VerifyAsync(path, ExportFormat.Step, CancellationToken.None);
            Assert.False(result.Success);
            Assert.Equal("E_VERIFY_STEP", result.ErrorCode);
            Assert.Contains("non-finite", result.ErrorMessage, StringComparison.OrdinalIgnoreCase);
        }
        finally
        {
            File.Delete(path);
        }
    }

    [Fact]
    public async Task StepWithMatchingLengthUnitPassesUnitVerification()
    {
        var path = Path.Combine(Path.GetTempPath(), "ExpertExport_" + Guid.NewGuid().ToString("N") + ".step");
        try
        {
            File.WriteAllText(path, ValidStepWithMillimetreUnit);
            var result = await new ExportFileVerifier().VerifyAsync(path, ExportFormat.Step, CancellationToken.None, DocumentLengthUnit.Millimeter);
            Assert.True(result.Success, result.ErrorMessage);
        }
        finally
        {
            File.Delete(path);
        }
    }

    [Fact]
    public async Task StepWithMismatchedLengthUnitFailsClearly()
    {
        var path = Path.Combine(Path.GetTempPath(), "ExpertExport_" + Guid.NewGuid().ToString("N") + ".step");
        try
        {
            File.WriteAllText(path, ValidStepWithMillimetreUnit);
            var result = await new ExportFileVerifier().VerifyAsync(path, ExportFormat.Step, CancellationToken.None, DocumentLengthUnit.Inch);
            Assert.False(result.Success);
            Assert.Equal("E_VERIFY_STEP_UNIT", result.ErrorCode);
            Assert.Contains("Expected in", result.ErrorMessage, StringComparison.OrdinalIgnoreCase);
            Assert.Contains("found mm", result.ErrorMessage, StringComparison.OrdinalIgnoreCase);
        }
        finally
        {
            File.Delete(path);
        }
    }

    [Fact]
    public async Task StepWithDerivedLengthUnitDoesNotConflictWithGeometryUnit()
    {
        var path = Path.Combine(Path.GetTempPath(), "ExpertExport_" + Guid.NewGuid().ToString("N") + ".step");
        try
        {
            var step = ValidStepWithMillimetreUnit.Replace(
                "#8=MANIFOLD_SOLID_BREP('model',#7);",
                "#8=MANIFOLD_SOLID_BREP('model',#7);\n" +
                "#9=(LENGTH_UNIT() NAMED_UNIT(*) SI_UNIT(.CENTI.,.METRE.));\n" +
                "#10=DERIVED_UNIT_ELEMENT(#9,-3.);\n" +
                "#11=DERIVED_UNIT((#10));\n" +
                "#12=(GEOMETRIC_REPRESENTATION_CONTEXT(3) GLOBAL_UNIT_ASSIGNED_CONTEXT((#1)) REPRESENTATION_CONTEXT('','3D'));");
            File.WriteAllText(path, step);
            var result = await new ExportFileVerifier().VerifyAsync(path, ExportFormat.Step, CancellationToken.None, DocumentLengthUnit.Millimeter);
            Assert.True(result.Success, result.ErrorMessage);
        }
        finally
        {
            File.Delete(path);
        }
    }

    [Fact]
    public async Task StepWithConflictingAssignedLengthUnitsFailsClearly()
    {
        var path = Path.Combine(Path.GetTempPath(), "ExpertExport_" + Guid.NewGuid().ToString("N") + ".step");
        try
        {
            var step = ValidStepWithMillimetreUnit.Replace(
                "#8=MANIFOLD_SOLID_BREP('model',#7);",
                "#8=MANIFOLD_SOLID_BREP('model',#7);\n" +
                "#9=(LENGTH_UNIT() NAMED_UNIT(*) SI_UNIT(.CENTI.,.METRE.));\n" +
                "#10=(GEOMETRIC_REPRESENTATION_CONTEXT(3) GLOBAL_UNIT_ASSIGNED_CONTEXT((#1,#9)) REPRESENTATION_CONTEXT('','3D'));");
            File.WriteAllText(path, step);
            var result = await new ExportFileVerifier().VerifyAsync(path, ExportFormat.Step, CancellationToken.None, DocumentLengthUnit.Millimeter);
            Assert.False(result.Success);
            Assert.Equal("E_VERIFY_STEP", result.ErrorCode);
            Assert.Contains("conflicting length-unit", result.ErrorMessage, StringComparison.OrdinalIgnoreCase);
        }
        finally
        {
            File.Delete(path);
        }
    }
    [Fact]
    public async Task StepWithSameAssignedLengthUnitInMultipleContextsPasses()
    {
        var path = Path.Combine(Path.GetTempPath(), "ExpertExport_" + Guid.NewGuid().ToString("N") + ".step");
        try
        {
            var step = ValidStepWithMillimetreUnit.Replace(
                "#8=MANIFOLD_SOLID_BREP('model',#7);",
                "#8=MANIFOLD_SOLID_BREP('model',#7);\n" +
                "#9=(LENGTH_UNIT() NAMED_UNIT(*) SI_UNIT(.MILLI.,.METRE.));\n" +
                "#10=(GEOMETRIC_REPRESENTATION_CONTEXT(3) GLOBAL_UNIT_ASSIGNED_CONTEXT((#1,#9)) REPRESENTATION_CONTEXT('','3D'));");
            File.WriteAllText(path, step);
            var result = await new ExportFileVerifier().VerifyAsync(path, ExportFormat.Step, CancellationToken.None, DocumentLengthUnit.Millimeter);
            Assert.True(result.Success, result.ErrorMessage);
        }
        finally
        {
            File.Delete(path);
        }
    }

    [Fact]
    public async Task StepWithConversionBasedDerivedUnitDoesNotConflictWithGeometryUnit()
    {
        var path = Path.Combine(Path.GetTempPath(), "ExpertExport_" + Guid.NewGuid().ToString("N") + ".step");
        try
        {
            var step = ValidStepWithMillimetreUnit.Replace(
                "#8=MANIFOLD_SOLID_BREP('model',#7);",
                "#8=MANIFOLD_SOLID_BREP('model',#7);\n" +
                "#9=(CONVERSION_BASED_UNIT('MILLIMETRE',#10) LENGTH_MEASURE_WITH_UNIT(LENGTH_MEASURE(1.0),#1));\n" +
                "#10=MEASURE_WITH_UNIT(LENGTH_MEASURE(1.0),#1);\n" +
                "#11=DERIVED_UNIT_ELEMENT(#9,-3.);\n" +
                "#12=DERIVED_UNIT((#11));\n" +
                "#13=(GEOMETRIC_REPRESENTATION_CONTEXT(3) GLOBAL_UNIT_ASSIGNED_CONTEXT((#1)) REPRESENTATION_CONTEXT('','3D'));");
            File.WriteAllText(path, step);
            var result = await new ExportFileVerifier().VerifyAsync(path, ExportFormat.Step, CancellationToken.None, DocumentLengthUnit.Millimeter);
            Assert.True(result.Success, result.ErrorMessage);
        }
        finally
        {
            File.Delete(path);
        }
    }

    [Fact]
    public async Task StepWithConflictingUnassignedLengthUnitsFailsClearly()
    {
        var path = Path.Combine(Path.GetTempPath(), "ExpertExport_" + Guid.NewGuid().ToString("N") + ".step");
        try
        {
            var step = ValidStepWithMillimetreUnit.Replace(
                "#8=MANIFOLD_SOLID_BREP('model',#7);",
                "#8=MANIFOLD_SOLID_BREP('model',#7);\n" +
                "#9=(LENGTH_UNIT() NAMED_UNIT(*) SI_UNIT(.CENTI.,.METRE.));");
            File.WriteAllText(path, step);
            var result = await new ExportFileVerifier().VerifyAsync(path, ExportFormat.Step, CancellationToken.None, DocumentLengthUnit.Millimeter);
            Assert.False(result.Success);
            Assert.Equal("E_VERIFY_STEP", result.ErrorCode);
            Assert.Contains("conflicting length-unit", result.ErrorMessage, StringComparison.OrdinalIgnoreCase);
        }
        finally
        {
            File.Delete(path);
        }
    }

    [Fact]
    public async Task StepWithAssignedCentimeterContextReportsExpectedUnit()
    {
        var path = Path.Combine(Path.GetTempPath(), "ExpertExport_" + Guid.NewGuid().ToString("N") + ".step");
        try
        {
            var step = ValidStepWithMillimetreUnit
                .Replace("#1=(LENGTH_UNIT() NAMED_UNIT(*) SI_UNIT(.MILLI.,.METRE.));",
                         "#1=(LENGTH_UNIT() NAMED_UNIT(*) SI_UNIT(.CENTI.,.METRE.));")
                .Replace(
                    "#8=MANIFOLD_SOLID_BREP('model',#7);",
                    "#8=MANIFOLD_SOLID_BREP('model',#7);\n" +
                    "#9=(GEOMETRIC_REPRESENTATION_CONTEXT(3) GLOBAL_UNIT_ASSIGNED_CONTEXT((#1)) REPRESENTATION_CONTEXT('','3D'));");
            File.WriteAllText(path, step);
            var result = await new ExportFileVerifier().VerifyAsync(path, ExportFormat.Step, CancellationToken.None, DocumentLengthUnit.Millimeter);
            Assert.False(result.Success);
            Assert.Equal("E_VERIFY_STEP_UNIT", result.ErrorCode);
            Assert.Contains("found cm", result.ErrorMessage, StringComparison.OrdinalIgnoreCase);
        }
        finally
        {
            File.Delete(path);
        }
    }
    private const string ValidStepWithMillimetreUnit = @"ISO-10303-21;
HEADER;
FILE_DESCRIPTION((''),'2;1');
FILE_SCHEMA(('AUTOMOTIVE_DESIGN { 1 0 10303 214 1 1 1 1 }'));
ENDSEC;
DATA;
#1=(LENGTH_UNIT() NAMED_UNIT(*) SI_UNIT(.MILLI.,.METRE.));
#2=CARTESIAN_POINT('',(0,0,0));
#3=CARTESIAN_POINT('',(10,0,0));
#4=CARTESIAN_POINT('',(0,10,0));
#5=CARTESIAN_POINT('',(0,0,10));
#6=DIRECTION('',(0,0,1));
#7=CLOSED_SHELL('',(#2,#3,#4,#5));
#8=MANIFOLD_SOLID_BREP('model',#7);
ENDSEC;
END-ISO-10303-21;
";

    private const string ValidStep = @"ISO-10303-21;
HEADER;
FILE_DESCRIPTION((''),'2;1');
FILE_SCHEMA(('AUTOMOTIVE_DESIGN { 1 0 10303 214 1 1 1 1 }'));
ENDSEC;
DATA;
#1=CARTESIAN_POINT('',(0,0,0));
#2=CARTESIAN_POINT('',(10,0,0));
#3=CARTESIAN_POINT('',(0,10,0));
#4=CARTESIAN_POINT('',(0,0,10));
#5=DIRECTION('',(0,0,1));
#6=CLOSED_SHELL('',(#1,#2,#3,#4));
#7=MANIFOLD_SOLID_BREP('model',#6);
ENDSEC;
END-ISO-10303-21;
";
}
