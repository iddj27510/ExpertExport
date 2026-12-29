using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using System.Threading;

namespace InventorExport.Engines.Verification;

public sealed class IndependentStlReport
{
    public bool IsBinary { get; set; }
    public int TriangleCount { get; set; }
    public IndependentStlBoundingBox BoundingBox { get; } = new();
    public List<string> Errors { get; } = new();

    public bool IsValid => Errors.Count == 0 && TriangleCount > 0 && BoundingBox.HasBounds;
}

public sealed class IndependentStlBoundingBox
{
    public double MinX { get; set; } = double.PositiveInfinity;
    public double MinY { get; set; } = double.PositiveInfinity;
    public double MinZ { get; set; } = double.PositiveInfinity;
    public double MaxX { get; set; } = double.NegativeInfinity;
    public double MaxY { get; set; } = double.NegativeInfinity;
    public double MaxZ { get; set; } = double.NegativeInfinity;

    public bool HasBounds =>
        !double.IsPositiveInfinity(MinX) &&
        !double.IsPositiveInfinity(MinY) &&
        !double.IsPositiveInfinity(MinZ);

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

/// <summary>
/// Independent binary/ASCII STL sanity parser. It validates structure, triangle count and finite
/// coordinates. It is not a mesh repair or printability validator.
/// </summary>
public static class IndependentStlParser
{
    public static IndependentStlReport Parse(string text) => Parse(text, CancellationToken.None);

    public static IndependentStlReport Parse(string text, CancellationToken cancellationToken)
    {
        var report = new IndependentStlReport();
        cancellationToken.ThrowIfCancellationRequested();
        if (string.IsNullOrWhiteSpace(text))
        {
            report.Errors.Add("STL text is empty.");
            return report;
        }

        var lines = text.Replace("\r\n", "\n").Replace('\r', '\n').Split('\n');
        var index = 0;
        SkipBlank(lines, ref index);
        if (index >= lines.Length || !lines[index].TrimStart().StartsWith("solid", StringComparison.OrdinalIgnoreCase))
        {
            report.Errors.Add("ASCII STL solid header is missing.");
            return report;
        }

        index++;
        var inFacet = false;
        var hasOuterLoop = false;
        var hasEndLoop = false;
        var vertexCount = 0;
        var ended = false;
        while (index < lines.Length)
        {
            cancellationToken.ThrowIfCancellationRequested();
            var line = lines[index].Trim();
            index++;
            if (line.Length == 0)
                continue;

            if (line.StartsWith("facet normal", StringComparison.OrdinalIgnoreCase))
            {
                if (inFacet || hasOuterLoop || hasEndLoop)
                {
                    report.Errors.Add("ASCII STL facet appears before the previous facet ended.");
                    return report;
                }
                var normal = line.Substring("facet normal".Length).Trim();
                if (!TryParseTriple(normal, out _, out _, out _))
                {
                    report.Errors.Add("ASCII STL facet normal is invalid.");
                    return report;
                }
                inFacet = true;
                report.TriangleCount++;
                continue;
            }

            if (string.Equals(line, "outer loop", StringComparison.OrdinalIgnoreCase))
            {
                if (!inFacet || hasOuterLoop)
                {
                    report.Errors.Add("ASCII STL outer loop is misplaced.");
                    return report;
                }
                hasOuterLoop = true;
                continue;
            }

            if (line.StartsWith("vertex", StringComparison.OrdinalIgnoreCase) &&
                (line.Length == 6 || char.IsWhiteSpace(line[6])))
            {
                if (!inFacet || !hasOuterLoop || hasEndLoop || vertexCount >= 3)
                {
                    report.Errors.Add("ASCII STL vertex is misplaced.");
                    return report;
                }
                if (!TryParseTriple(line.Substring(6), out var x, out var y, out var z))
                {
                    report.Errors.Add("ASCII STL vertex contains a non-finite or invalid coordinate.");
                    return report;
                }
                report.BoundingBox.Include(x, y, z);
                vertexCount++;
                continue;
            }

            if (string.Equals(line, "endloop", StringComparison.OrdinalIgnoreCase))
            {
                if (!inFacet || !hasOuterLoop || hasEndLoop || vertexCount != 3)
                {
                    report.Errors.Add("ASCII STL endloop must follow exactly three vertices.");
                    return report;
                }
                hasEndLoop = true;
                continue;
            }

            if (string.Equals(line, "endfacet", StringComparison.OrdinalIgnoreCase))
            {
                if (!inFacet || !hasOuterLoop || !hasEndLoop || vertexCount != 3)
                {
                    report.Errors.Add("ASCII STL endfacet is incomplete.");
                    return report;
                }
                inFacet = false;
                hasOuterLoop = false;
                hasEndLoop = false;
                vertexCount = 0;
                continue;
            }

            if (line.StartsWith("endsolid", StringComparison.OrdinalIgnoreCase))
            {
                if (inFacet || report.TriangleCount == 0)
                {
                    report.Errors.Add("ASCII STL endsolid is misplaced or contains no triangles.");
                    return report;
                }
                ended = true;
                index--;
                break;
            }

            report.Errors.Add("Unexpected ASCII STL record: " + Truncate(line, 80));
            return report;
        }

        SkipBlank(lines, ref index);
        if (!ended || index >= lines.Length || !lines[index].TrimStart().StartsWith("endsolid", StringComparison.OrdinalIgnoreCase))
            report.Errors.Add("ASCII STL endsolid marker is missing.");
        else
        {
            index++;
            SkipBlank(lines, ref index);
            if (index < lines.Length)
                report.Errors.Add("ASCII STL contains data after endsolid.");
        }

        return report;
    }

    public static IndependentStlReport ParseFile(string path, CancellationToken cancellationToken)
    {
        var report = new IndependentStlReport();
        cancellationToken.ThrowIfCancellationRequested();
        var length = new FileInfo(path).Length;
        if (length < 15)
        {
            report.Errors.Add("STL file is too small.");
            return report;
        }

        using (var stream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read))
        {
            var header = new byte[84];
            var read = stream.Read(header, 0, header.Length);
            if (read == header.Length)
            {
                var triangleCount = BitConverter.ToUInt32(header, 80);
                if (triangleCount > 0 && 84L + (long)triangleCount * 50L == length)
                {
                    report.IsBinary = true;
                    ParseBinary(stream, triangleCount, report, cancellationToken);
                    return report;
                }
            }

            if (read < 5 || Encoding.ASCII.GetString(header, 0, 5).Equals("solid", StringComparison.OrdinalIgnoreCase))
            {
                stream.Position = 0;
                using var reader = new StreamReader(stream, Encoding.ASCII, true, 1024, leaveOpen: true);
                return Parse(reader.ReadToEnd(), cancellationToken);
            }
        }

        report.Errors.Add("STL header is neither a valid binary triangle table nor ASCII solid data.");
        return report;
    }

    private static void ParseBinary(Stream stream, uint triangleCount, IndependentStlReport report, CancellationToken cancellationToken)
    {
        if (triangleCount > int.MaxValue)
        {
            report.Errors.Add("STL triangle count exceeds the supported range.");
            return;
        }

        var record = new byte[50];
        for (var i = 0; i < triangleCount; i++)
        {
            if ((i & 4095) == 0)
                cancellationToken.ThrowIfCancellationRequested();
            if (stream.Read(record, 0, record.Length) != record.Length)
            {
                report.Errors.Add("Binary STL triangle table is truncated.");
                return;
            }

            for (var value = 0; value < 12; value++)
            {
                var coordinate = BitConverter.ToSingle(record, value * 4);
                if (!IsFinite(coordinate))
                {
                    report.Errors.Add("Binary STL contains a non-finite normal or vertex coordinate.");
                    return;
                }
            }

            for (var vertex = 0; vertex < 3; vertex++)
            {
                var offset = 12 + vertex * 12;
                report.BoundingBox.Include(
                    BitConverter.ToSingle(record, offset),
                    BitConverter.ToSingle(record, offset + 4),
                    BitConverter.ToSingle(record, offset + 8));
            }
        }

        report.TriangleCount = checked((int)triangleCount);
        if (stream.Position != stream.Length)
            report.Errors.Add("Binary STL contains trailing data.");
    }

    private static bool TryParseTriple(string value, out double x, out double y, out double z)
    {
        x = y = z = 0;
        var parts = value.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries);
        if (parts.Length != 3)
            return false;
        return TryParseFinite(parts[0], out x) &&
               TryParseFinite(parts[1], out y) &&
               TryParseFinite(parts[2], out z);
    }

    private static bool TryParseFinite(string value, out double result) =>
        double.TryParse(value, NumberStyles.Float, CultureInfo.InvariantCulture, out result) &&
        IsFinite(result);

    private static bool IsFinite(double value) => !double.IsNaN(value) && !double.IsInfinity(value);

    private static void SkipBlank(string[] lines, ref int index)
    {
        while (index < lines.Length && string.IsNullOrWhiteSpace(lines[index]))
            index++;
    }

    private static string Truncate(string value, int length) =>
        value.Length <= length ? value : value.Substring(0, length);
}
