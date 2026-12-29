using InventorExport.UI;

var failures = 0;
void Check(string name, bool ok, string detail)
{
    Console.WriteLine(name + "=" + (ok ? "PASS" : "FAIL") + " | " + detail);
    if (!ok) failures++;
}

var status = ApprenticeServerService.GetStatus();
var inspect = ApprenticeServerService.Inspect(@"C:\does-not-exist.ipt");
var report = ApprenticeServerService.GetReportLines();
var guidance = ApprenticeServerService.BuildGuidance();

Console.WriteLine("APPRENTICE_REGISTERED=" + status.IsRegistered);
Console.WriteLine("APPRENTICE_STATUS=" + status.StatusText);
Console.WriteLine("APPRENTICE_VERSION=" + status.Version);
Console.WriteLine("APPRENTICE_PROBE=" + inspect.ProbeStatus);
Console.WriteLine("APPRENTICE_ERROR=" + status.Error);
Console.WriteLine("APPRENTICE_GUIDANCE=" + guidance.Replace(Environment.NewLine, " | "));

Check("APPRENTICE_COM_NOT_AVAILABLE", !status.IsAvailable, status.StatusText);
Check("APPRENTICE_PROBE_DISABLED", inspect.ProbeStatus == "DISABLED", inspect.ProbeStatus);
Check("APPRENTICE_VERSION_DISABLED", status.Version == "DISABLED", status.Version);
Check("APPRENTICE_ERROR_EXPLICIT", status.Error.Contains("disabled", StringComparison.OrdinalIgnoreCase), status.Error);
Check("APPRENTICE_GUIDANCE_V1", guidance.Contains("not used by Expert Export V1", StringComparison.OrdinalIgnoreCase) && guidance.Contains("No Apprentice COM", StringComparison.OrdinalIgnoreCase), guidance);
Check("APPRENTICE_REPORT_DISABLED", report.Any(line => line.StartsWith("ApprenticeServerProbe=DISABLED", StringComparison.OrdinalIgnoreCase)), string.Join(" | ", report));
Check("APPRENTICE_NO_FEATURE_COUNTS", inspect.FeatureCount is null && inspect.SurfaceBodyCount is null, $"features={inspect.FeatureCount?.ToString() ?? "UNKNOWN"} bodies={inspect.SurfaceBodyCount?.ToString() ?? "UNKNOWN"}");
Console.WriteLine("HARNESS_RESULT=" + (failures == 0 ? "PASS" : "FAIL"));
return failures == 0 ? 0 : 1;