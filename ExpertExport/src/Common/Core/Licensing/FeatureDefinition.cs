namespace InventorExport.Core;

/// <summary>
/// Immutable metadata for one feature.
/// </summary>
public sealed class FeatureDefinition
{
    public FeatureDefinition(Feature feature, Edition requiredEdition, FeatureAvailability availability, string description)
    {
        Feature = feature;
        RequiredEdition = requiredEdition;
        Availability = availability;
        Description = description ?? string.Empty;
    }

    public Feature Feature { get; }

    /// <summary>Stable serialized feature ID used by licence payloads.</summary>
    public string Id => Feature.ToString();

    /// <summary>Stable acceptance-test identifier for release evidence.</summary>
    public string AcceptanceTestId => "EE-" + Feature.ToString();

    public Edition RequiredEdition { get; }

    public FeatureAvailability Availability { get; }

    public string Description { get; }
}