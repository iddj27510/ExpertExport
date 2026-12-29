using System;
using System.IO;
using System.Linq;
using System.Text.Json;
using InventorExport.Engines;
using Xunit;

namespace InventorExport.Engines.Tests;

public sealed class BomReportServiceTests
{
    [Fact]
    public void BuildAggregatesQuantityAndGroupsByScopeFolderAndMaterial()
    {
        var report = BomReportService.Build(new[]
        {
            new BomReportInput
            {
                Candidate = new ExportCandidate
                {
                    FullPath = @"C:\fixtures\A.ipt", DisplayName = "A", Qty = 2,
                    Material = "Steel", ScopeRoot = "ActiveAssemblyTree"
                }
            },
            new BomReportInput
            {
                Candidate = new ExportCandidate
                {
                    FullPath = @"C:\fixtures\B.ipt", DisplayName = "B", Qty = 3,
                    Material = "Steel", ScopeRoot = @"D:\folder"
                }
            }
        }, new DateTimeOffset(2026, 12, 15, 0, 0, 0, TimeSpan.Zero));

        Assert.Equal(2, report.TotalCandidates);
        Assert.Equal(5, report.TotalQuantity);
        Assert.Equal(2, Assert.Single(report.ByMaterial).CandidateCount);
        Assert.Equal(5, Assert.Single(report.ByMaterial).TotalQuantity);
        Assert.Equal(2, report.ByScopeRoot.Count);
        Assert.Equal(5, report.BySourceFolder.Single(group => group.Key == @"C:\fixtures").TotalQuantity);
    }

    [Fact]
    public void CsvEscapesCommasQuotesAndNewLines()
    {
        var report = BomReportService.Build(new[]
        {
            new BomReportInput
            {
                Candidate = new ExportCandidate
                {
                    FullPath = "C:\\fixtures\\A,1.ipt", DisplayName = "A\"1", Material = "Steel\nS235"
                }
            }
        });

        var csv = report.ToCsv();

        Assert.Contains("\"C:\\fixtures\\A,1.ipt\"", csv);
        Assert.Contains("\"A\"\"1\"", csv);
        Assert.Contains("\"Steel\nS235\"", csv);
    }

    [Fact]
    public void JsonIsValidAndEscapesStrings()
    {
        var report = BomReportService.Build(new[]
        {
            new BomReportInput
            {
                Candidate = new ExportCandidate
                {
                    FullPath = "C:\\fixtures\\A.ipt", DisplayName = "A\"1", Material = "Steel\\S235"
                }
            }
        });

        using var document = JsonDocument.Parse(report.ToJson());
        var root = document.RootElement;
        Assert.Equal(1, root.GetProperty("totalCandidates").GetInt32());
        Assert.Equal(1, root.GetProperty("totalQuantity").GetInt32());
        Assert.Equal("A\"1", root.GetProperty("rows")[0].GetProperty("displayName").GetString());
        Assert.Equal("Steel\\S235", root.GetProperty("rows")[0].GetProperty("material").GetString());
    }
}
