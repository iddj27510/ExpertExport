using System;
using System.Collections.Generic;
using System.Linq;

namespace InventorExport.Engines;

public sealed class InventorDocumentState
{
    public InventorDocumentState(IEnumerable<OpenDocumentSnapshot> documents)
    {
        Documents = (documents ?? throw new ArgumentNullException(nameof(documents))).ToList().AsReadOnly();
    }

    public IReadOnlyList<OpenDocumentSnapshot> Documents { get; }
}