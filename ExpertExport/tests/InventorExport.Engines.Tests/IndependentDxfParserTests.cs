using InventorExport.Engines.Verification;
using Xunit;

namespace InventorExport.Engines.Tests
{
    public class IndependentDxfParserTests
    {
        private static readonly string ClosedFixture = @"0
SECTION
2
HEADER
9
$INSUNITS
70
4
9
$MEASUREMENT
70
1
0
ENDSEC
0
SECTION
2
TABLES
0
TABLE
2
LAYER
70
1
0
LAYER
2
OUTER
70
0
62
7
6
CONTINUOUS
0
ENDTAB
0
ENDSEC
0
SECTION
2
ENTITIES
0
LWPOLYLINE
90
4
70
1
10
0
20
0
10
100
20
0
10
100
20
50
10
0
20
50
0
LINE
8
OUTER
10
0
20
0
11
100
21
50
0
CIRCLE
8
OUTER
10
50
20
25
30
0
40
5
0
ENDSEC
0
EOF
".Replace("\r\n", "\n").Replace('\r', '\n');

        [Fact]
        public void ParsesClosedPolylineAndHeaderUnits()
        {
            var report = IndependentDxfParser.Parse(ClosedFixture);

            Assert.True(report.IsValid);
            Assert.Equal(4, report.InsUnits);
            Assert.Equal(1, report.Measurement);
            Assert.Equal(1, report.LwPolylineCount);
            Assert.Equal(1, report.ClosedLwPolylineCount);
            Assert.Equal(0, report.OpenLwPolylineCount);
        }

        [Fact]
        public void ReportsOpenPolyline()
        {
            var report = IndependentDxfParser.Parse(ClosedFixture.Replace("70\n1\n10\n0\n20\n0", "70\n0\n10\n0\n20\n0"));

            Assert.True(report.IsValid);
            Assert.Equal(0, report.ClosedLwPolylineCount);
            Assert.Equal(1, report.OpenLwPolylineCount);
        }

        [Fact]
        public void ComputesBoundingBoxAndEntityCounts()
        {
            var report = IndependentDxfParser.Parse(ClosedFixture);

            Assert.Equal(3, report.EntityCount);
            Assert.Equal(1, report.LineCount);
            Assert.Equal(1, report.CircleCount);
            Assert.True(report.BoundingBox.HasBounds);
            Assert.Equal(0.0, report.BoundingBox.MinX);
            Assert.Equal(0.0, report.BoundingBox.MinY);
            Assert.Equal(100.0, report.BoundingBox.MaxX);
            Assert.Equal(50.0, report.BoundingBox.MaxY);
        }

        [Fact]
        public void CountsUniqueLayersCaseInsensitively()
        {
            var report = IndependentDxfParser.Parse(ClosedFixture.Replace("2\nOUTER\n70\n0", "2\nOUTER\n70\n0\n0\nLAYER\n2\nouter\n70\n0"));

            Assert.Equal(1, report.LayerCount);
        }

        [Fact]
        public void RejectsMissingEof()
        {
            var report = IndependentDxfParser.Parse(ClosedFixture.Replace("0\nEOF\n", string.Empty));

            Assert.False(report.IsValid);
            Assert.Contains(report.Errors, error => error.Contains("EOF"));
        }

        [Fact]
        public void RejectsBinaryDxf()
        {
            var report = IndependentDxfParser.Parse("AutoCAD Binary DXF\r\n");

            Assert.False(report.IsValid);
            Assert.Contains(report.Errors, error => error.Contains("Binary DXF"));
        }

        [Fact]
        public void RejectsInvalidGroupCode()
        {
            var report = IndependentDxfParser.Parse("0\nSECTION\n2\nHEADER\nX\n1\n0\nENDSEC\n0\nEOF\n");

            Assert.False(report.IsValid);
            Assert.Contains(report.Errors, error => error.Contains("Invalid DXF group code"));
        }

        [Fact]
        public void RejectsNonFiniteLineCoordinate()
        {
            var report = IndependentDxfParser.Parse(ClosedFixture.Replace("10\n0\n20\n0\n11\n100", "10\n0\n20\n0\n11\nNaN"));

            Assert.False(report.IsValid);
            Assert.Contains(report.Errors, error => error.Contains("not a finite number"));
        }

        [Fact]
        public void RejectsMissingLineCoordinate()
        {
            var report = IndependentDxfParser.Parse(ClosedFixture.Replace("11\n100\n21\n50", "11\n100"));

            Assert.False(report.IsValid);
            Assert.Contains(report.Errors, error => error.Contains("LINE end Y is missing"));
        }

        [Fact]
        public void RejectsZeroRadiusCircle()
        {
            var report = IndependentDxfParser.Parse(ClosedFixture.Replace("40\n5", "40\n0"));

            Assert.False(report.IsValid);
            Assert.Contains(report.Errors, error => error.Contains("CIRCLE radius must be greater than zero"));
        }

        [Fact]
        public void RejectsZeroLengthLine()
        {
            var report = IndependentDxfParser.Parse(ClosedFixture.Replace("11\n100\n21\n50", "11\n0\n21\n0"));

            Assert.False(report.IsValid);
            Assert.Contains(report.Errors, error => error.Contains("zero-length"));
        }

        [Fact]
        public void AcceptsCrLfLineEndings()
        {
            var report = IndependentDxfParser.Parse(ClosedFixture.Replace("\n", "\r\n"));

            Assert.True(report.IsValid);
            Assert.Equal(3, report.EntityCount);
        }
    }
}