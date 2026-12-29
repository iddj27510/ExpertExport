using InventorExport.Engines;
using InventorExport.Engines.Verification;
using Xunit;

namespace InventorExport.Engines.Tests
{
    public class IndependentStepParserTests
    {
        private static readonly string ValidStep = @"ISO-10303-21;
HEADER;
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
".Replace("\r\n", "\n").Replace('\r', '\n');

        [Fact]
        public void ParsesAp214GeometryAndReferences()
        {
            var report = IndependentStepParser.Parse(ValidStep);

            Assert.True(report.IsValid, string.Join(" | ", report.Errors));
            Assert.Equal("AUTOMOTIVE_DESIGN { 1 0 10303 214 1 1 1 1 }", report.Schema);
            Assert.Equal(7, report.EntityCount);
            Assert.Equal(1, report.ShapeEntityCount);
            Assert.Equal(1, report.SolidEntityCount);
            Assert.Equal(1, report.ClosedShellCount);
            Assert.Equal(4, report.CartesianPointCount);
            Assert.Equal(1, report.DirectionCount);
            Assert.Equal(0.0, report.BoundingBox.MinX);
            Assert.Equal(10.0, report.BoundingBox.MaxY);
        }

        [Theory]
        [InlineData("#8=(LENGTH_UNIT() NAMED_UNIT(*) SI_UNIT(.MILLI.,.METRE.));", DocumentLengthUnit.Millimeter)]
        [InlineData("#8=(LENGTH_UNIT() NAMED_UNIT(*) SI_UNIT(.CENTI.,.METRE.));", DocumentLengthUnit.Centimeter)]
        [InlineData("#8=(LENGTH_UNIT() NAMED_UNIT(*) SI_UNIT($,.METRE.));", DocumentLengthUnit.Meter)]
        [InlineData("#8=(CONVERSION_BASED_UNIT('INCH',#9) LENGTH_UNIT());", DocumentLengthUnit.Inch)]
        public void ParsesStepLengthUnitDeclarations(string unitEntity, DocumentLengthUnit expected)
        {
            var step = ValidStep.Replace("ENDSEC;\nEND-ISO-10303-21;", unitEntity + "\nENDSEC;\nEND-ISO-10303-21;");
            // Add the conversion measure reference used by the inch fixture so reference validation remains valid.
            if (expected == DocumentLengthUnit.Inch)
                step = step.Replace(unitEntity, unitEntity + "\n#9=LENGTH_MEASURE_WITH_UNIT(LENGTH_MEASURE(25.4),#8);");

            var report = IndependentStepParser.Parse(step);

            Assert.True(report.IsValid, string.Join(" | ", report.Errors));
            Assert.Equal(expected, report.LengthUnit);
        }

        [Fact]
        public void RejectsNonAp214Schema()
        {
            var report = IndependentStepParser.Parse(ValidStep.Replace("AUTOMOTIVE_DESIGN", "CONFIG_CONTROL_DESIGN"));

            Assert.False(report.IsValid);
            Assert.Contains(report.Errors, error => error.Contains("not AP214"));
        }

        [Fact]
        public void RejectsMissingEntityReference()
        {
            var report = IndependentStepParser.Parse(ValidStep.Replace("'model',#6", "'model',#99"));

            Assert.False(report.IsValid);
            Assert.Contains(report.Errors, error => error.Contains("missing #99"));
        }

        [Fact]
        public void RejectsZeroSizeBoundingBox()
        {
            var step = ValidStep
                .Replace("(10,0,0)", "(0,0,0)")
                .Replace("(0,10,0)", "(0,0,0)")
                .Replace("(0,0,10)", "(0,0,0)");
            var report = IndependentStepParser.Parse(step);

            Assert.False(report.IsValid);
            Assert.Contains(report.Errors, error => error.Contains("zero-size"));
        }

        [Fact]
        public void RejectsMissingEndMarker()
        {
            var report = IndependentStepParser.Parse(ValidStep.Replace("END-ISO-10303-21;", string.Empty));

            Assert.False(report.IsValid);
            Assert.Contains(report.Errors, error => error.Contains("END-ISO-10303-21"));
        }

        [Fact]
        public void RejectsMalformedDataStatement()
        {
            var report = IndependentStepParser.Parse(ValidStep.Replace("#7=MANIFOLD_SOLID_BREP('model',#6);", "#7 MANIFOLD_SOLID_BREP('model',#6);"));

            Assert.False(report.IsValid);
            Assert.Contains(report.Errors, error => error.Contains("Malformed STEP DATA statement"));
        }

        [Fact]
        public void AcceptsCommentsAndCrLf()
        {
            var report = IndependentStepParser.Parse("/* exchange file */\r\n" + ValidStep.Replace("\n", "\r\n"));

            Assert.True(report.IsValid, string.Join(" | ", report.Errors));
        }
    }
}
