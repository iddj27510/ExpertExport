using System;

namespace InventorExport.Engines;

/// <summary>Result of one literal, non-overlapping find/replace pass.</summary>
public sealed class BatchRenameResult
{
    public BatchRenameResult(string original, string value, int matchCount)
    {
        Original = original;
        Value = value;
        MatchCount = matchCount;
    }

    public string Original { get; }

    public string Value { get; }

    public int MatchCount { get; }

    public bool Changed => MatchCount > 0 && !string.Equals(Original, Value, StringComparison.Ordinal);
}

/// <summary>Literal batch find/replace with deterministic match counting.</summary>
public sealed class BatchRenameService
{
    public BatchRenameResult Apply(string? input, BatchRenameOptions? options)
    {
        var original = input ?? string.Empty;
        if (options is null || !options.IsActive)
            return new BatchRenameResult(original, original, 0);

        var comparison = options.CaseSensitive
            ? StringComparison.Ordinal
            : StringComparison.OrdinalIgnoreCase;
        var find = options.Find;
        var replace = options.Replace;
        var builder = new System.Text.StringBuilder(original.Length);
        var index = 0;
        var matchCount = 0;

        while (index < original.Length)
        {
            var match = original.IndexOf(find, index, comparison);
            if (match < 0)
            {
                builder.Append(original, index, original.Length - index);
                break;
            }

            builder.Append(original, index, match - index);
            builder.Append(replace);
            matchCount++;
            index = match + find.Length;
        }

        if (matchCount == 0)
            return new BatchRenameResult(original, original, 0);

        return new BatchRenameResult(original, builder.ToString(), matchCount);
    }
}
