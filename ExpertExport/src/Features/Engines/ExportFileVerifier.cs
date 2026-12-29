using System;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using InventorExport.Engines.Verification;

namespace InventorExport.Engines;

/// <summary>Read-only structural and basic geometric-sanity verification. It is not a full CAD-kernel validator.</summary>
public sealed class ExportFileVerifier
{
    /// <summary>Verifies an export file using the asynchronous API contract.</summary>
    public Task<ExportResult> VerifyAsync(string path, ExportFormat format, CancellationToken cancellationToken, DocumentLengthUnit? expectedLengthUnit = null)
    {
        return Task.FromResult(Verify(path, format, cancellationToken, expectedLengthUnit));
    }

    /// <summary>Verifies an export file synchronously on the caller's thread.</summary>
    public ExportResult Verify(string path, ExportFormat format, CancellationToken cancellationToken, DocumentLengthUnit? expectedLengthUnit = null)
    {
        try
        {
            cancellationToken.ThrowIfCancellationRequested();
            if (!File.Exists(path))
                return ExportResult.Fail("E_VERIFY_MISSING", "Output file does not exist.");
            var length = new FileInfo(path).Length;
            if (length == 0)
                return ExportResult.Fail("E_VERIFY_EMPTY", "Output file is empty.");

            if (format == ExportFormat.Dxf)
                return VerifyDxf(path, cancellationToken, expectedLengthUnit);
            if (format == ExportFormat.Step)
                return VerifyStep(path, cancellationToken, expectedLengthUnit);
            if (format == ExportFormat.Pdf)
                return VerifyPdf(path, cancellationToken);
            if (format == ExportFormat.Stl)
            {
                var report = IndependentStlParser.ParseFile(path, cancellationToken);
                return report.IsValid
                    ? ExportResult.Ok(path)
                    : ExportResult.Fail("E_VERIFY_STL", "STL geometry verification failed: " + string.Join(" ", report.Errors.Take(3)));
            }

            return ExportResult.Fail("E_VERIFY_FORMAT", "Unsupported output format.");
        }
        catch (OperationCanceledException)
        {
            return ExportResult.Fail("E_USER_CANCEL", "Verification was cancelled.");
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or FormatException)
        {
            return ExportResult.Fail("E_VERIFY_IO", ex.Message);
        }
    }

    private static ExportResult VerifyPdf(string path, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        var length = new FileInfo(path).Length;
        if (length < 8)
            return ExportResult.Fail("E_VERIFY_PDF", "PDF file is too small.");

        using (var stream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read))
        {
            var headerBytes = new byte[5];
            if (stream.Read(headerBytes, 0, headerBytes.Length) != headerBytes.Length ||
                !string.Equals(Encoding.ASCII.GetString(headerBytes), "%PDF-", StringComparison.Ordinal))
                return ExportResult.Fail("E_VERIFY_PDF", "PDF header validation failed.");

            stream.Seek(Math.Max(0, length - 1024), SeekOrigin.Begin);
            var tailBytes = new byte[(int)Math.Min(1024, length - stream.Position)];
            var read = stream.Read(tailBytes, 0, tailBytes.Length);
            var tail = Encoding.ASCII.GetString(tailBytes, 0, read);
            if (tail.IndexOf("%%EOF", StringComparison.Ordinal) < 0)
                return ExportResult.Fail("E_VERIFY_PDF", "PDF end marker validation failed.");
        }
        return ExportResult.Ok(path);
    }

    private static ExportResult VerifyStep(string path, CancellationToken cancellationToken, DocumentLengthUnit? expectedLengthUnit)
    {
        var text = ReadVerificationText(path);
        cancellationToken.ThrowIfCancellationRequested();
        var report = IndependentStepParser.Parse(text, cancellationToken);
        if (!report.IsValid)
            return ExportResult.Fail("E_VERIFY_STEP", "STEP geometry verification failed: " + string.Join(" ", report.Errors.Take(3)));
        if (expectedLengthUnit is { } expected && expected != DocumentLengthUnit.Unknown && report.LengthUnit != expected)
        {
            return ExportResult.Fail(
                "E_VERIFY_STEP_UNIT",
                $"STEP length unit mismatch. Expected {DocumentUnits.GetSymbol(expected)}, found {DocumentUnits.GetSymbol(report.LengthUnit)}.");
        }
        return ExportResult.Ok(path);
    }

    private static ExportResult VerifyDxf(string path, CancellationToken cancellationToken, DocumentLengthUnit? expectedLengthUnit)
    {
        var text = ReadVerificationText(path);
        cancellationToken.ThrowIfCancellationRequested();
        var report = IndependentDxfParser.Parse(text, cancellationToken);
        if (!report.IsValid)
            return ExportResult.Fail("E_VERIFY_DXF", "DXF geometry verification failed: " + string.Join(" ", report.Errors.Take(3)));
        if (expectedLengthUnit is { } expected && expected != DocumentLengthUnit.Unknown)
        {
            var expectedCode = DocumentUnits.ToDxfInsUnits(expected);
            if (expectedCode is null)
                return ExportResult.Fail("E_VERIFY_DXF_UNIT", $"No DXF INSUNITS mapping exists for {DocumentUnits.GetSymbol(expected)}.");
            if (report.InsUnits != expectedCode.Value)
            {
                return ExportResult.Fail(
                    "E_VERIFY_DXF_UNIT",
                    $"DXF length unit mismatch. Expected {DocumentUnits.GetSymbol(expected)} (INSUNITS={expectedCode.Value}), found INSUNITS={report.InsUnits}.");
            }
        }
        return ExportResult.Ok(path);
    }

    private static string ReadVerificationText(string path)
    {
        var length = new FileInfo(path).Length;
        if (length > RuntimeLimits.VerificationMaxTextBytes)
            throw new FormatException("Output file exceeds the 512 MB verification limit.");

        using (var reader = new StreamReader(path, Encoding.ASCII, detectEncodingFromByteOrderMarks: true))
        {
            return reader.ReadToEnd();
        }
    }
}
