using System;
using System.IO;
using Inventor;
using InventorExport.Engines;

namespace InventorExport.AddIn;

internal static class InventorCollectorHelpers
{
    public static string GetDocumentFolder(dynamic document)
    {
        try
        {
            var path = Convert.ToString(document.FullFileName) ?? string.Empty;
            return string.IsNullOrWhiteSpace(path) ? string.Empty : System.IO.Path.GetDirectoryName(path) ?? string.Empty;
        }
        catch
        {
            return string.Empty;
        }
    }

    public static bool IsSheetMetalDocument(dynamic document)
    {
        dynamic? definition = null;
        try
        {
            definition = document.ComponentDefinition;
            if ((ObjectTypeEnum)definition.Type == ObjectTypeEnum.kSheetMetalComponentDefinitionObject)
                return true;
        }
        catch
        {
            // ignore
        }
        finally
        {
            InventorExportEngineSupport.ReleaseComObject(definition, "ComponentDefinition", "COLLECT");
        }

        try
        {
            return string.Equals(
                Convert.ToString(document.SubType),
                "{9C464203-9BAE-11D3-8BAD-0060B0CE6BB4}",
                StringComparison.OrdinalIgnoreCase);
        }
        catch
        {
            return false;
        }
    }

    public static InventorDocumentKind ReadDocumentKind(dynamic document)
    {
        try
        {
            var kind = (DocumentTypeEnum)document.DocumentType switch
            {
                DocumentTypeEnum.kPartDocumentObject => InventorDocumentKind.Part,
                DocumentTypeEnum.kAssemblyDocumentObject => InventorDocumentKind.Assembly,
                DocumentTypeEnum.kDrawingDocumentObject => InventorDocumentKind.Drawing,
                DocumentTypeEnum.kPresentationDocumentObject => InventorDocumentKind.Presentation,
                _ => InventorDocumentKind.Unknown
            };
            if (kind != InventorDocumentKind.Unknown)
                return kind;
        }
        catch
        {
            // Extension fallback below remains available when COM detection fails.
        }

        try
        {
            return InventorDocumentKindExtensions.FromExtension(Convert.ToString(document.FullFileName));
        }
        catch
        {
            return InventorDocumentKind.Unknown;
        }
    }

    public static dynamic? FindOpenDocument(dynamic application, string fullPath)
    {
        foreach (dynamic document in application.Documents)
        {
            try
            {
                if (string.Equals(
                        Convert.ToString(document.FullFileName),
                        fullPath,
                        StringComparison.OrdinalIgnoreCase))
                    return document;
            }
            catch
            {
                // Ignore documents that cannot expose FullFileName.
            }
        }

        return null;
    }

    public static string ReadPropertySetName(dynamic propertySet)
    {
        try
        {
            var value = Convert.ToString(propertySet.Name);
            if (!string.IsNullOrWhiteSpace(value))
                return value;
        }
        catch
        {
            // ignore
        }
        try
        {
            var value = Convert.ToString(propertySet.DisplayName);
            if (!string.IsNullOrWhiteSpace(value))
                return value;
        }
        catch
        {
            // ignore
        }
        try
        {
            var value = Convert.ToString(propertySet.InternalName);
            if (!string.IsNullOrWhiteSpace(value))
                return value;
        }
        catch
        {
            // ignore
        }
        return string.Empty;
    }

    public static bool IsUserDefinedPropertySet(dynamic propertySet, string setName)
    {
        if (setName.IndexOf("User Defined", StringComparison.OrdinalIgnoreCase) >= 0)
            return true;
        try
        {
            if (Convert.ToString(propertySet.DisplayName).IndexOf("User Defined", StringComparison.OrdinalIgnoreCase) >= 0)
                return true;
        }
        catch
        {
            // ignore
        }
        try
        {
            if (Convert.ToString(propertySet.InternalName).IndexOf("User Defined", StringComparison.OrdinalIgnoreCase) >= 0)
                return true;
        }
        catch
        {
            // ignore
        }
        return false;
    }
}
