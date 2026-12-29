using System;
using System.Collections.Generic;
using System.IO;

namespace InventorExport.Engines.Feedback;

public sealed class FeedbackPackageOptions
{
    public string OutputDirectory { get; set; } = Path.Combine(Path.GetTempPath(), LogNames.AppDataFolderName, "Feedback");
    public string ApplicationVersion { get; set; } = "UNKNOWN";
    public string SupportEmail { get; set; } = ProductInfo.SupportEmail;
    public IEnumerable<string>? EnvironmentLines { get; set; }
    public DateTimeOffset? CreatedUtc { get; set; }
    public ZipCompressionMode CompressionMode { get; set; } = ZipCompressionMode.Optimal;
}