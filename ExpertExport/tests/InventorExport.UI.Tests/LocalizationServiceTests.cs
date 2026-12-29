using System.Globalization;
using System.Linq;
using System.Resources;
using InventorExport.UI.Localization;
using Xunit;

namespace InventorExport.UI.Tests;

[Collection("Localization")]
public sealed class LocalizationServiceTests
{
    [Fact]
    public void SupportedLanguagesMatchInventor2027Set()
    {
        var codes = LocalizationService.GetSupportedLanguages()
            .Select(language => language.Code)
            .ToArray();

        Assert.Equal(new[]
        {
            "en", "cs", "fr", "de", "it", "ja", "ko",
            "pl", "pt-BR", "ru", "zh-CN", "zh-TW", "es"
        }, codes);
    }

    [Theory]
    [InlineData("en_US", "en")]
    [InlineData("cs_CZ", "cs")]
    [InlineData("fr_FR", "fr")]
    [InlineData("de_DE", "de")]
    [InlineData("it_IT", "it")]
    [InlineData("ja_JP", "ja")]
    [InlineData("ko_KR", "ko")]
    [InlineData("pl_PL", "pl")]
    [InlineData("pt_BR", "pt-BR")]
    [InlineData("ru_RU", "ru")]
    [InlineData("zh_CN", "zh-CN")]
    [InlineData("zh_TW", "zh-TW")]
    [InlineData("zh-HK", "zh-TW")]
    [InlineData("es_ES", "es")]
    [InlineData("unknown", "en")]
    public void LanguageCodesNormalize(string input, string expected)
    {
        Assert.Equal(expected, LocalizationService.GetCode(input));
    }

    [Fact]
    public void EverySupportedCultureHasCompleteResources()
    {
        var manager = new ResourceManager(
            "InventorExport.UI.Localization.Strings",
            typeof(LocalizationService).Assembly);
        var neutral = manager.GetResourceSet(CultureInfo.InvariantCulture, true, false);
        Assert.NotNull(neutral);
        var neutralKeys = neutral.Cast<System.Collections.DictionaryEntry>()
            .Select(entry => (string)entry.Key)
            .OrderBy(key => key, System.StringComparer.Ordinal)
            .ToArray();

        foreach (var language in LocalizationService.GetSupportedLanguages())
        {
            var culture = CultureInfo.GetCultureInfo(language.Code);
            var resources = manager.GetResourceSet(culture, true, true);
            Assert.NotNull(resources);
            var resourceKeys = resources.Cast<System.Collections.DictionaryEntry>()
                .Select(entry => (string)entry.Key)
                .OrderBy(key => key, System.StringComparer.Ordinal)
                .ToArray();
            Assert.True(neutralKeys.SequenceEqual(resourceKeys, System.StringComparer.Ordinal), language.Code + " resource keys do not match English.");
        }
    }

    [Theory]
    [InlineData("en")]
    [InlineData("cs")]
    [InlineData("fr")]
    [InlineData("de")]
    [InlineData("it")]
    [InlineData("ja")]
    [InlineData("ko")]
    [InlineData("pl")]
    [InlineData("pt-BR")]
    [InlineData("ru")]
    [InlineData("zh-CN")]
    [InlineData("zh-TW")]
    [InlineData("es")]
    public void CommonUiKeysTranslateInEveryCulture(string code)
    {
        var previous = LocalizationService.CurrentLanguage;
        try
        {
            LocalizationService.SetLanguage(code);
            Assert.False(string.IsNullOrWhiteSpace(LocalizationService.Translate("Mode")));
            Assert.False(string.IsNullOrWhiteSpace(LocalizationService.Translate("Language")));
            Assert.False(string.IsNullOrWhiteSpace(LocalizationService.Translate("Quick Export output")));
        }
        finally
        {
            LocalizationService.SetLanguage(previous);
        }
    }

    [Fact]
    public void SetLanguageDoesNotChangeProcessCultures()
    {
        var previousCulture = CultureInfo.CurrentCulture;
        var previousUiCulture = CultureInfo.CurrentUICulture;
        var previousLanguage = LocalizationService.CurrentLanguage;
        try
        {
            LocalizationService.SetLanguage("de");
            Assert.Equal(previousCulture, CultureInfo.CurrentCulture);
            Assert.Equal(previousUiCulture, CultureInfo.CurrentUICulture);
        }
        finally
        {
            LocalizationService.SetLanguage(previousLanguage);
        }
    }

    [Fact]
    public void FormatUsesResourceCulture()
    {
        var previous = LocalizationService.CurrentLanguage;
        try
        {
            LocalizationService.SetLanguage("de");
            var value = LocalizationService.Format("{0}", 1234.5);
            Assert.Contains("1234,5", value);
        }
        finally
        {
            LocalizationService.SetLanguage(previous);
        }
    }
}
