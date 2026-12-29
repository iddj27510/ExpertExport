using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;

namespace InventorExport.Engines.Verification
{
    public sealed class IndependentStepBoundingBox
    {
        public double MinX { get; set; } = double.PositiveInfinity;
        public double MinY { get; set; } = double.PositiveInfinity;
        public double MinZ { get; set; } = double.PositiveInfinity;
        public double MaxX { get; set; } = double.NegativeInfinity;
        public double MaxY { get; set; } = double.NegativeInfinity;
        public double MaxZ { get; set; } = double.NegativeInfinity;

        public bool HasBounds
        {
            get { return !double.IsPositiveInfinity(MinX) && !double.IsPositiveInfinity(MinY) && !double.IsPositiveInfinity(MinZ); }
        }

        public void Include(double x, double y, double z)
        {
            MinX = Math.Min(MinX, x);
            MinY = Math.Min(MinY, y);
            MinZ = Math.Min(MinZ, z);
            MaxX = Math.Max(MaxX, x);
            MaxY = Math.Max(MaxY, y);
            MaxZ = Math.Max(MaxZ, z);
        }
    }

    public sealed class IndependentStepReport
    {
        public string Schema { get; set; } = string.Empty;
        public DocumentLengthUnit LengthUnit { get; set; } = DocumentLengthUnit.Unknown;
        public int EntityCount { get; set; }
        public int ShapeEntityCount { get; set; }
        public int SolidEntityCount { get; set; }
        public int ClosedShellCount { get; set; }
        public int CartesianPointCount { get; set; }
        public int DirectionCount { get; set; }
        public bool HasEndMarker { get; set; }
        public IndependentStepBoundingBox BoundingBox { get; } = new IndependentStepBoundingBox();
        public List<string> Errors { get; } = new List<string>();

        public bool IsValid
        {
            get { return Errors.Count == 0 && HasEndMarker && EntityCount > 0 && ShapeEntityCount > 0 && BoundingBox.HasBounds; }
        }
    }

    /// <summary>
    /// Independent ASCII STEP AP214 sanity parser. It validates exchange syntax, entity references,
    /// finite geometry coordinates and the presence of a solid/surface representation. It is not a
    /// full CAD-kernel BRep validator and does not prove manufacturing suitability.
    /// </summary>
    public static class IndependentStepParser
    {
        private static readonly Regex SchemaRegex = new Regex(
            @"FILE_SCHEMA\s*\(\s*\(\s*'([^']+)'",
            RegexOptions.IgnoreCase | RegexOptions.Singleline | RegexOptions.Compiled);

        private static readonly Regex EntityRegex = new Regex(
            @"^#(?<id>\d+)\s*=\s*(?<type>[A-Za-z0-9_]+)\s*\((?<body>.*)\)\s*$",
            RegexOptions.Singleline | RegexOptions.Compiled);

        private static readonly Regex ComplexEntityRegex = new Regex(
            @"^#(?<id>\d+)\s*=\s*\((?<body>.*)\)\s*$",
            RegexOptions.Singleline | RegexOptions.Compiled);

        private static readonly Regex ReferenceRegex = new Regex(
            @"#(?<id>\d+)",
            RegexOptions.Compiled);

        private static readonly Regex PointRegex = new Regex(
            @"^'(?:[^']|'')*'\s*,\s*\((?<coordinates>[^)]*)\)",
            RegexOptions.Singleline | RegexOptions.Compiled);

        private static readonly Regex SiLengthUnitRegex = new Regex(
            @"SI_UNIT\s*\(\s*(?<prefix>\.[A-Z]+\.|\$)\s*,\s*\.METRE\.\s*\)",
            RegexOptions.IgnoreCase | RegexOptions.Singleline | RegexOptions.Compiled);

        private static readonly Regex ConversionLengthUnitRegex = new Regex(
            @"CONVERSION_BASED_UNIT\s*\(\s*'([^']+)'",
            RegexOptions.IgnoreCase | RegexOptions.Singleline | RegexOptions.Compiled);

        private static readonly HashSet<string> SolidTypes = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            "MANIFOLD_SOLID_BREP",
            "BREP_WITH_VOIDS",
            "FACETED_BREP",
            "TRIANGULATED_FACE_SET"
        };

        private static readonly HashSet<string> SurfaceTypes = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            "SHELL_BASED_SURFACE_MODEL",
            "GEOMETRIC_CURVE_SET",
            "TESSELLATED_SHAPE_REPRESENTATION",
            "MANIFOLD_SURFACE_SHAPE_REPRESENTATION",
            "ADVANCED_BREP_SHAPE_REPRESENTATION"
        };

        private sealed class StepEntity
        {
            public int Id { get; set; }
            public string Type { get; set; } = string.Empty;
            public string Body { get; set; } = string.Empty;
            public List<int> References { get; } = new List<int>();
        }

        public static IndependentStepReport Parse(string text)
        {
            return Parse(text, CancellationToken.None);
        }

        public static IndependentStepReport Parse(string text, CancellationToken cancellationToken)
        {
            var report = new IndependentStepReport();
            cancellationToken.ThrowIfCancellationRequested();
            if (string.IsNullOrWhiteSpace(text))
            {
                report.Errors.Add("STEP text is empty.");
                return report;
            }

            var normalized = StripComments(text).TrimStart('\uFEFF', ' ', '\t', '\r', '\n');
            if (!normalized.StartsWith("ISO-10303-21;", StringComparison.Ordinal))
            {
                report.Errors.Add("STEP ISO-10303-21 header is missing.");
                return report;
            }

            var schemaMatch = SchemaRegex.Match(normalized);
            if (!schemaMatch.Success)
            {
                report.Errors.Add("STEP FILE_SCHEMA declaration is missing.");
            }
            else
            {
                report.Schema = schemaMatch.Groups[1].Value;
                if (!report.Schema.StartsWith("AUTOMOTIVE_DESIGN", StringComparison.OrdinalIgnoreCase))
                    report.Errors.Add("STEP schema is not AP214 AUTOMOTIVE_DESIGN: " + report.Schema + ".");
            }

            var endMatches = Regex.Matches(normalized, @"END-ISO-10303-21\s*;", RegexOptions.IgnoreCase);
            report.HasEndMarker = endMatches.Count == 1;
            if (!report.HasEndMarker)
                report.Errors.Add("STEP must contain exactly one END-ISO-10303-21 marker.");

            var dataStart = Regex.Match(normalized, @"\bDATA\s*;", RegexOptions.IgnoreCase);
            if (!dataStart.Success)
            {
                report.Errors.Add("STEP DATA section is missing.");
                return report;
            }

            var dataEnd = Regex.Match(normalized.Substring(dataStart.Index + dataStart.Length), @"\bENDSEC\s*;", RegexOptions.IgnoreCase);
            if (!dataEnd.Success)
            {
                report.Errors.Add("STEP DATA section is missing ENDSEC.");
                return report;
            }

            var data = normalized.Substring(
                dataStart.Index + dataStart.Length,
                dataEnd.Index);
            var statements = SplitStatements(StripComments(data));
            var entities = new Dictionary<int, StepEntity>();

            foreach (var statement in statements)
            {
                cancellationToken.ThrowIfCancellationRequested();
                if (string.IsNullOrWhiteSpace(statement))
                    continue;

                var match = EntityRegex.Match(statement);
                var type = string.Empty;
                if (match.Success)
                {
                    type = match.Groups["type"].Value.ToUpperInvariant();
                }
                else
                {
                    match = ComplexEntityRegex.Match(statement);
                    if (!match.Success)
                    {
                        report.Errors.Add("Malformed STEP DATA statement: " + Truncate(statement, 120));
                        continue;
                    }
                    type = "COMPLEX";
                }

                if (!int.TryParse(match.Groups["id"].Value, NumberStyles.Integer, CultureInfo.InvariantCulture, out var id) || id <= 0)
                {
                    report.Errors.Add("STEP entity id is invalid: " + match.Groups["id"].Value);
                    continue;
                }

                if (entities.ContainsKey(id))
                {
                    report.Errors.Add("STEP entity id is duplicated: #" + id.ToString(CultureInfo.InvariantCulture) + ".");
                    continue;
                }

                var body = match.Groups["body"].Value;
                var entity = new StepEntity { Id = id, Type = type, Body = body };
                foreach (Match reference in ReferenceRegex.Matches(RemoveQuotedStrings(body)))
                {
                    if (int.TryParse(reference.Groups["id"].Value, NumberStyles.Integer, CultureInfo.InvariantCulture, out var referencedId))
                        entity.References.Add(referencedId);
                }
                entities.Add(id, entity);
            }

            ResolveLengthUnit(entities, report);
            report.EntityCount = entities.Count;
            if (entities.Count == 0)
                report.Errors.Add("STEP DATA section contains no entities.");

            foreach (var entity in entities.Values)
            {
                foreach (var referencedId in entity.References)
                {
                    if (!entities.ContainsKey(referencedId))
                        report.Errors.Add("STEP entity #" + entity.Id.ToString(CultureInfo.InvariantCulture) + " references missing #" + referencedId.ToString(CultureInfo.InvariantCulture) + ".");
                }
            }

            foreach (var entity in entities.Values)
            {
                cancellationToken.ThrowIfCancellationRequested();
                if (SolidTypes.Contains(entity.Type))
                {
                    report.ShapeEntityCount++;
                    report.SolidEntityCount++;
                }
                else if (SurfaceTypes.Contains(entity.Type))
                {
                    report.ShapeEntityCount++;
                }
                else if (entity.Type == "CLOSED_SHELL")
                {
                    report.ClosedShellCount++;
                }
                else if (entity.Type == "CARTESIAN_POINT")
                {
                    report.CartesianPointCount++;
                    ParseCoordinates(entity.Body, report, 3);
                }
                else if (entity.Type == "DIRECTION")
                {
                    report.DirectionCount++;
                    ParseCoordinates(entity.Body, report, 3, requireNonZero: true, includeInBoundingBox: false);
                }
            }

            if (report.ShapeEntityCount == 0)
                report.Errors.Add("STEP DATA contains no supported solid or surface representation.");
            if (report.SolidEntityCount > 0 && report.ClosedShellCount == 0)
                report.Errors.Add("STEP solid representation has no CLOSED_SHELL.");
            if (report.CartesianPointCount < 3)
                report.Errors.Add("STEP geometry contains fewer than three CARTESIAN_POINT entities.");
            if (report.BoundingBox.HasBounds)
            {
                var extentX = report.BoundingBox.MaxX - report.BoundingBox.MinX;
                var extentY = report.BoundingBox.MaxY - report.BoundingBox.MinY;
                var extentZ = report.BoundingBox.MaxZ - report.BoundingBox.MinZ;
                if (double.IsNaN(extentX) || double.IsInfinity(extentX) ||
                    double.IsNaN(extentY) || double.IsInfinity(extentY) ||
                    double.IsNaN(extentZ) || double.IsInfinity(extentZ) ||
                    Math.Max(Math.Max(extentX, extentY), extentZ) <= 1e-9)
                {
                    report.Errors.Add("STEP geometry has a zero-size or non-finite bounding box.");
                }
            }

            return report;
        }

        private static void ResolveLengthUnit(IReadOnlyDictionary<int, StepEntity> entities, IndependentStepReport report)
        {
            var assignedUnitIds = new HashSet<int>();
            foreach (var entity in entities.Values)
            {
                var context = Regex.Match(
                    entity.Body,
                    @"GLOBAL_UNIT_ASSIGNED_CONTEXT\s*\(\s*\((?<refs>[^)]*)\)\s*\)",
                    RegexOptions.IgnoreCase | RegexOptions.Singleline);
                if (!context.Success)
                    continue;
                foreach (Match reference in ReferenceRegex.Matches(context.Groups["refs"].Value))
                {
                    if (int.TryParse(reference.Groups["id"].Value, NumberStyles.Integer, CultureInfo.InvariantCulture, out var unitId))
                        assignedUnitIds.Add(unitId);
                }
            }

            var units = new HashSet<DocumentLengthUnit>();
            var hasAssignedLengthUnit = false;
            foreach (var unitId in assignedUnitIds)
            {
                if (!entities.TryGetValue(unitId, out var unitEntity) ||
                    unitEntity.Body.IndexOf("LENGTH_UNIT", StringComparison.OrdinalIgnoreCase) < 0)
                    continue;
                hasAssignedLengthUnit = true;
                var unit = ParseStepLengthUnit(unitEntity.Body);
                if (unit != DocumentLengthUnit.Unknown)
                    units.Add(unit);
            }

            if (!hasAssignedLengthUnit)
            {
                foreach (var entity in entities.Values)
                {
                    if (entity.Body.IndexOf("LENGTH_UNIT", StringComparison.OrdinalIgnoreCase) < 0)
                        continue;
                    var unit = ParseStepLengthUnit(entity.Body);
                    if (unit != DocumentLengthUnit.Unknown)
                        units.Add(unit);
                }
            }

            if (units.Count == 1)
                report.LengthUnit = units.Single();
            else if (units.Count > 1)
                report.Errors.Add("STEP contains conflicting length-unit declarations.");
        }

        private static DocumentLengthUnit ParseStepLengthUnit(string body)
        {
            var si = SiLengthUnitRegex.Match(body);
            if (si.Success)
            {
                return si.Groups["prefix"].Value.ToUpperInvariant() switch
                {
                    ".MILLI." => DocumentLengthUnit.Millimeter,
                    ".CENTI." => DocumentLengthUnit.Centimeter,
                    "$" => DocumentLengthUnit.Meter,
                    _ => DocumentLengthUnit.Unknown
                };
            }

            var conversion = ConversionLengthUnitRegex.Match(body);
            return conversion.Success
                ? DocumentUnits.FromInventorName(conversion.Groups[1].Value)
                : DocumentLengthUnit.Unknown;
        }

        private static void ParseCoordinates(string body, IndependentStepReport report, int expectedDimensions, bool requireNonZero = false, bool includeInBoundingBox = true)
        {
            var match = PointRegex.Match(body);
            if (!match.Success)
            {
                report.Errors.Add("STEP geometric entity has malformed coordinates.");
                return;
            }

            var values = match.Groups["coordinates"].Value.Split(',');
            if (values.Length < 2 || values.Length > expectedDimensions)
            {
                report.Errors.Add("STEP geometric entity has an invalid coordinate dimension count.");
                return;
            }

            var coordinates = new double[expectedDimensions];
            for (var i = 0; i < values.Length; i++)
            {
                if (!double.TryParse(values[i].Trim(), NumberStyles.Float, CultureInfo.InvariantCulture, out coordinates[i]) ||
                    double.IsNaN(coordinates[i]) || double.IsInfinity(coordinates[i]))
                {
                    report.Errors.Add("STEP geometric entity contains a non-finite coordinate.");
                    return;
                }
            }

            if (requireNonZero && coordinates.All(value => Math.Abs(value) <= 1e-15))
                report.Errors.Add("STEP DIRECTION entity has a zero vector.");

            if (includeInBoundingBox)
                report.BoundingBox.Include(coordinates[0], coordinates[1], coordinates[2]);
        }

        private static List<string> SplitStatements(string text)
        {
            var statements = new List<string>();
            var builder = new StringBuilder();
            var quoted = false;
            for (var i = 0; i < text.Length; i++)
            {
                var character = text[i];
                if (character == '\'')
                {
                    if (quoted && i + 1 < text.Length && text[i + 1] == '\'')
                    {
                        builder.Append("''");
                        i++;
                        continue;
                    }
                    quoted = !quoted;
                }

                if (character == ';' && !quoted)
                {
                    statements.Add(builder.ToString().Trim());
                    builder.Clear();
                }
                else
                {
                    builder.Append(character);
                }
            }

            if (builder.Length > 0)
                AddTrailingStatement(statements, builder.ToString());
            return statements;
        }

        private static void AddTrailingStatement(List<string> statements, string statement)
        {
            if (!string.IsNullOrWhiteSpace(statement))
                statements.Add(statement.Trim());
        }

        private static string StripComments(string text)
        {
            var builder = new StringBuilder();
            var quoted = false;
            for (var i = 0; i < text.Length; i++)
            {
                var character = text[i];
                if (character == '\'')
                {
                    if (quoted && i + 1 < text.Length && text[i + 1] == '\'')
                    {
                        builder.Append("''");
                        i++;
                        continue;
                    }
                    quoted = !quoted;
                }

                if (!quoted && character == '/' && i + 1 < text.Length && text[i + 1] == '*')
                {
                    var end = text.IndexOf("*/", i + 2, StringComparison.Ordinal);
                    if (end < 0)
                    {
                        builder.Append(' ');
                        break;
                    }
                    builder.Append(' ');
                    i = end + 1;
                    continue;
                }

                builder.Append(character);
            }
            return builder.ToString();
        }

        private static string RemoveQuotedStrings(string text)
        {
            var builder = new StringBuilder();
            var quoted = false;
            for (var i = 0; i < text.Length; i++)
            {
                var character = text[i];
                if (character == '\'')
                {
                    if (quoted && i + 1 < text.Length && text[i + 1] == '\'')
                    {
                        i++;
                        continue;
                    }
                    quoted = !quoted;
                    builder.Append(' ');
                    continue;
                }

                if (!quoted)
                    builder.Append(character);
            }
            return builder.ToString();
        }

        private static string Truncate(string value, int length)
        {
            return value.Length <= length ? value : value.Substring(0, length) + "...";
        }
    }
}
