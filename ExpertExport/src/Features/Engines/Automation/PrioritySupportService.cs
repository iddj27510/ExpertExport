using System;
using System.IO;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Json;
using System.Text;

namespace InventorExport.Engines;

/// <summary>Creates a local support handoff artifact without licence or account requirements.</summary>
public sealed class PrioritySupportService
{
    public PrioritySupportRequest Create(string subject, string description, string outputFolder)
    {
        if (string.IsNullOrWhiteSpace(subject)) throw new ArgumentException("Subject is required.", nameof(subject));
        if (string.IsNullOrWhiteSpace(description)) throw new ArgumentException("Description is required.", nameof(description));
        if (string.IsNullOrWhiteSpace(outputFolder)) throw new ArgumentException("Output folder is required.", nameof(outputFolder));

        Directory.CreateDirectory(outputFolder);
        var stamp = DateTimeOffset.UtcNow.ToString("yyyyMMdd-HHmmss");
        var jsonPath = Path.Combine(outputFolder, "ExpertExport-Local-Support-" + stamp + ".json");
        var textPath = Path.Combine(outputFolder, "ExpertExport-Local-Support-" + stamp + ".txt");
        var request = new PrioritySupportRequest
        {
            RequestId = Guid.NewGuid().ToString("N"),
            CreatedUtc = DateTimeOffset.UtcNow,
            Tier = "FREE",
            Priority = "NORMAL",
            Subject = subject.Trim(),
            Description = description.Trim(),
            SupportEmail = "iddjiddj1@gmail.com",
            JsonPath = jsonPath,
            TextPath = textPath,
            EmailSubject = "[Expert Export] " + subject.Trim()
        };
        using (var stream = File.Create(jsonPath))
        {
            var serializer = new DataContractJsonSerializer(typeof(PrioritySupportRequest));
            serializer.WriteObject(stream, request);
        }
        var text = string.Join(Environment.NewLine,
            "Expert Export local support request",
            "RequestId: " + request.RequestId,
            "CreatedUtc: " + request.CreatedUtc.ToString("O"),
            "Tier: " + request.Tier,
            "Priority: " + request.Priority,
            "Subject: " + request.Subject,
            "EmailSubject: " + request.EmailSubject,
            "SupportEmail: " + request.SupportEmail,
            string.Empty,
            request.Description);
        File.WriteAllText(textPath, text, new UTF8Encoding(false));
        return request;
    }
}

public sealed class PrioritySupportRequest
{
    public string RequestId { get; set; } = string.Empty;
    public DateTimeOffset CreatedUtc { get; set; }
    public string Tier { get; set; } = "FREE";
    public string Priority { get; set; } = "NORMAL";
    public string Subject { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string SupportEmail { get; set; } = string.Empty;
    public string JsonPath { get; set; } = string.Empty;
    public string TextPath { get; set; } = string.Empty;
    public string EmailSubject { get; set; } = string.Empty;
}
