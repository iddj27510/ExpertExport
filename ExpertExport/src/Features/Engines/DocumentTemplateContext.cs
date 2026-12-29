using System;
using System.Collections.Generic;

namespace InventorExport.Engines;

public sealed class DocumentTemplateContext
{
    public DocumentTemplateContext(string documentName)
    {
        DocumentName = documentName ?? throw new ArgumentNullException(nameof(documentName));
    }

    public string DocumentName { get; }

    public IDictionary<string, string> Properties { get; } = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

    public IDictionary<string, string> CustomProperties { get; } = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

    public DateTimeOffset UtcNow { get; set; } = DateTimeOffset.UtcNow;

    public int Counter { get; set; } = 1;

    public string OccurrencePath { get; set; } = string.Empty;

    public string OccurrenceName { get; set; } = string.Empty;

    public string ScopeRoot { get; set; } = string.Empty;

    public int Quantity { get; set; } = 1;

    public string UserName { get; set; } = Environment.UserName;

    public string MachineName { get; set; } = Environment.MachineName;

    public string Format { get; set; } = string.Empty;

    public string Thickness { get; set; } = string.Empty;

    public string SheetNumber { get; set; } = string.Empty;

    public string SheetName { get; set; } = string.Empty;
}
