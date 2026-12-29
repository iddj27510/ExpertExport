using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading;

namespace InventorExport.Engines.Verification
{
    public sealed class IndependentDxfBoundingBox
    {
        public double MinX { get; set; } = double.PositiveInfinity;
        public double MinY { get; set; } = double.PositiveInfinity;
        public double MaxX { get; set; } = double.NegativeInfinity;
        public double MaxY { get; set; } = double.NegativeInfinity;

        public bool HasBounds
        {
            get { return !double.IsPositiveInfinity(MinX) && !double.IsPositiveInfinity(MinY); }
        }

        public void Include(double x, double y)
        {
            MinX = Math.Min(MinX, x);
            MinY = Math.Min(MinY, y);
            MaxX = Math.Max(MaxX, x);
            MaxY = Math.Max(MaxY, y);
        }
    }

    public sealed class IndependentDxfReport
    {
        public int EntityCount { get; set; }
        public int LineCount { get; set; }
        public int CircleCount { get; set; }
        public int ArcCount { get; set; }
        public int LwPolylineCount { get; set; }
        public int ClosedLwPolylineCount { get; set; }
        public int OpenLwPolylineCount { get; set; }
        public int LayerCount { get; set; }
        public int InsUnits { get; set; } = -1;
        public int Measurement { get; set; } = -1;
        public bool HasEof { get; set; }
        public IndependentDxfBoundingBox BoundingBox { get; } = new IndependentDxfBoundingBox();
        public List<string> Errors { get; } = new List<string>();

        public bool IsValid
        {
            get { return Errors.Count == 0 && HasEof && EntityCount > 0 && BoundingBox.HasBounds; }
        }
    }

    public static class IndependentDxfParser
    {
        private sealed class DxfPair
        {
            public int Code { get; set; }
            public string Value { get; set; } = string.Empty;
        }

        private sealed class DxfEntity
        {
            public string Type { get; set; } = string.Empty;
            public List<DxfPair> Pairs { get; } = new List<DxfPair>();
        }

        public static IndependentDxfReport Parse(string text)
        {
            return Parse(text, CancellationToken.None);
        }

        public static IndependentDxfReport Parse(string text, CancellationToken cancellationToken)
        {
            var report = new IndependentDxfReport();
            cancellationToken.ThrowIfCancellationRequested();
            if (string.IsNullOrWhiteSpace(text))
            {
                report.Errors.Add("DXF text is empty.");
                return report;
            }

            if (text.TrimStart().StartsWith("AutoCAD Binary DXF", StringComparison.OrdinalIgnoreCase))
            {
                report.Errors.Add("Binary DXF is not supported by the independent ASCII parser.");
                return report;
            }

            var lines = text.Replace("\r\n", "\n").Replace('\r', '\n').Split('\n');
            if (lines.Length > 0 && lines[lines.Length - 1].Length == 0)
            {
                lines = lines.Take(lines.Length - 1).ToArray();
            }

            if (lines.Length % 2 != 0)
            {
                report.Errors.Add("DXF group-code/value line count is odd.");
                return report;
            }

            var pairs = new List<DxfPair>();
            for (var i = 0; i < lines.Length; i += 2)
            {
                if ((i & 1023) == 0)
                    cancellationToken.ThrowIfCancellationRequested();

                int code;
                if (!int.TryParse(lines[i].Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out code))
                {
                    report.Errors.Add("Invalid DXF group code: " + lines[i]);
                    return report;
                }

                pairs.Add(new DxfPair { Code = code, Value = lines[i + 1] });
            }

            var layers = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            string section = string.Empty;
            var sections = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            bool sectionPending = false;
            bool layerPending = false;
            string headerVariable = string.Empty;
            DxfEntity? current = null;

            foreach (var pair in pairs)
            {
                cancellationToken.ThrowIfCancellationRequested();
                if (pair.Code == 0 && string.Equals(pair.Value, "SECTION", StringComparison.OrdinalIgnoreCase))
                {
                    if (sectionPending || !string.IsNullOrEmpty(section))
                        report.Errors.Add("DXF SECTION record appears inside another section.");
                    sectionPending = true;
                    current = null;
                    continue;
                }

                if (sectionPending)
                {
                    if (pair.Code == 2)
                    {
                        section = pair.Value.Trim().ToUpperInvariant();
                        sectionPending = false;
                        if (!sections.Add(section))
                            report.Errors.Add("DXF section is duplicated: " + section + ".");
                    }
                    continue;
                }

                if (pair.Code == 0 && string.Equals(pair.Value, "ENDSEC", StringComparison.OrdinalIgnoreCase))
                {
                    if (current != null)
                    {
                        ProcessEntity(current, report);
                        current = null;
                    }
                    if (string.IsNullOrEmpty(section))
                        report.Errors.Add("DXF ENDSEC record has no matching SECTION.");
                    section = string.Empty;
                    continue;
                }

                if (pair.Code == 0 && string.Equals(pair.Value, "EOF", StringComparison.OrdinalIgnoreCase))
                {
                    if (current != null)
                    {
                        ProcessEntity(current, report);
                        current = null;
                    }
                    report.HasEof = true;
                    break;
                }

                if (section == "HEADER")
                {
                    if (pair.Code == 9)
                    {
                        headerVariable = pair.Value.ToUpperInvariant();
                    }
                    else if (pair.Code == 70)
                    {
                        var value = ParseInt(pair.Value);
                        if (string.Equals(headerVariable, "$INSUNITS", StringComparison.Ordinal))
                        {
                            report.InsUnits = value;
                        }
                        else if (string.Equals(headerVariable, "$MEASUREMENT", StringComparison.Ordinal))
                        {
                            report.Measurement = value;
                        }
                    }
                    continue;
                }

                if (section == "TABLES")
                {
                    if (pair.Code == 0 && string.Equals(pair.Value, "LAYER", StringComparison.OrdinalIgnoreCase))
                    {
                        layerPending = true;
                    }
                    else if (layerPending && pair.Code == 2)
                    {
                        layers.Add(pair.Value);
                        layerPending = false;
                    }
                    continue;
                }

                if (section != "ENTITIES")
                {
                    continue;
                }

                if (pair.Code == 0)
                {
                    if (current != null)
                    {
                        ProcessEntity(current, report);
                    }

                    current = new DxfEntity { Type = pair.Value.Trim().ToUpperInvariant() };
                }
                else if (current != null)
                {
                    current.Pairs.Add(pair);
                }
            }

            if (current != null)
            {
                ProcessEntity(current, report);
            }

            if (sectionPending)
                report.Errors.Add("DXF SECTION record is missing its section name.");
            if (!string.IsNullOrEmpty(section))
                report.Errors.Add("DXF section is missing ENDSEC: " + section + ".");
            if (!sections.Contains("ENTITIES"))
                report.Errors.Add("DXF ENTITIES section was not found.");
            report.LayerCount = layers.Count;
            if (!report.HasEof)
            {
                report.Errors.Add("DXF EOF marker is missing.");
            }
            if (report.EntityCount == 0)
            {
                report.Errors.Add("DXF contains no entities.");
            }
            if (report.EntityCount > 0 && !report.BoundingBox.HasBounds)
            {
                report.Errors.Add("DXF contains no supported geometric entities with finite coordinates.");
            }

            return report;
        }

        private static void ProcessEntity(DxfEntity entity, IndependentDxfReport report)
        {
            report.EntityCount++;
            if (entity.Type == "LINE")
            {
                report.LineCount++;
                var x1 = ReadDouble(entity, 10, report, "LINE start X");
                var y1 = ReadDouble(entity, 20, report, "LINE start Y");
                var x2 = ReadDouble(entity, 11, report, "LINE end X");
                var y2 = ReadDouble(entity, 21, report, "LINE end Y");
                if (x1.HasValue && y1.HasValue && x2.HasValue && y2.HasValue)
                {
                    var distance = Math.Sqrt(Math.Pow(x2.Value - x1.Value, 2) + Math.Pow(y2.Value - y1.Value, 2));
                    if (double.IsNaN(distance) || double.IsInfinity(distance) || distance <= 1e-12)
                        report.Errors.Add("LINE has a zero-length or non-finite geometry.");
                    report.BoundingBox.Include(x1.Value, y1.Value);
                    report.BoundingBox.Include(x2.Value, y2.Value);
                }
            }
            else if (entity.Type == "CIRCLE")
            {
                report.CircleCount++;
                var cx = ReadDouble(entity, 10, report, "CIRCLE center X");
                var cy = ReadDouble(entity, 20, report, "CIRCLE center Y");
                var radius = ReadDouble(entity, 40, report, "CIRCLE radius");
                if (cx.HasValue && cy.HasValue && radius.HasValue)
                {
                    if (radius.Value <= 0)
                        report.Errors.Add("CIRCLE radius must be greater than zero.");
                    report.BoundingBox.Include(cx.Value - radius.Value, cy.Value - radius.Value);
                    report.BoundingBox.Include(cx.Value + radius.Value, cy.Value + radius.Value);
                }
            }
            else if (entity.Type == "ARC")
            {
                report.ArcCount++;
                var cx = ReadDouble(entity, 10, report, "ARC center X");
                var cy = ReadDouble(entity, 20, report, "ARC center Y");
                var radius = ReadDouble(entity, 40, report, "ARC radius");
                ReadDouble(entity, 50, report, "ARC start angle");
                ReadDouble(entity, 51, report, "ARC end angle");
                if (cx.HasValue && cy.HasValue && radius.HasValue)
                {
                    if (radius.Value <= 0)
                        report.Errors.Add("ARC radius must be greater than zero.");
                    report.BoundingBox.Include(cx.Value - radius.Value, cy.Value - radius.Value);
                    report.BoundingBox.Include(cx.Value + radius.Value, cy.Value + radius.Value);
                }
            }
            else if (entity.Type == "LWPOLYLINE")
            {
                report.LwPolylineCount++;
                var closed = (ParseInt(GetValue(entity, 70)) & 1) == 1;
                if (closed)
                {
                    report.ClosedLwPolylineCount++;
                }
                else
                {
                    report.OpenLwPolylineCount++;
                }

                var vertexCount = 0;
                for (var i = 0; i < entity.Pairs.Count; i++)
                {
                    if (entity.Pairs[i].Code != 10)
                        continue;

                    vertexCount++;
                    var x = ParseDouble(entity.Pairs[i].Value, report, "LWPOLYLINE vertex X");
                    var y = 0.0;
                    var hasY = false;
                    for (var j = i + 1; j < entity.Pairs.Count; j++)
                    {
                        if (entity.Pairs[j].Code == 10)
                            break;
                        if (entity.Pairs[j].Code == 20)
                        {
                            y = ParseDouble(entity.Pairs[j].Value, report, "LWPOLYLINE vertex Y");
                            hasY = true;
                            break;
                        }
                    }

                    if (!hasY)
                        report.Errors.Add("LWPOLYLINE vertex is missing its Y coordinate.");
                    report.BoundingBox.Include(x, y);
                }

                if (vertexCount < 2)
                    report.Errors.Add("LWPOLYLINE must contain at least two vertices.");
            }
        }

        private static double? ReadDouble(DxfEntity entity, int code, IndependentDxfReport report, string label)
        {
            var pair = entity.Pairs.FirstOrDefault(p => p.Code == code);
            if (pair == null)
            {
                report.Errors.Add(label + " is missing.");
                return null;
            }

            return ParseDouble(pair.Value, report, label);
        }

        private static double ParseDouble(string value, IndependentDxfReport report, string label)
        {
            double result;
            if (!double.TryParse(value, NumberStyles.Float, CultureInfo.InvariantCulture, out result) ||
                double.IsNaN(result) || double.IsInfinity(result))
            {
                report.Errors.Add(label + " is not a finite number.");
                return 0.0;
            }

            return result;
        }

        private static string GetValue(DxfEntity entity, int code)
        {
            var pair = entity.Pairs.FirstOrDefault(p => p.Code == code);
            return pair == null ? "0" : pair.Value;
        }

        private static int ParseInt(string value)
        {
            int result;
            return int.TryParse(value, NumberStyles.Integer, CultureInfo.InvariantCulture, out result) ? result : 0;
        }
    }
}
