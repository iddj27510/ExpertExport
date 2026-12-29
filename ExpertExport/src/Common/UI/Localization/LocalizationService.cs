using System;
using System.Collections.Generic;
using System.Globalization;
using System.Resources;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Automation;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Data;
using System.Windows.Media;

namespace InventorExport.UI.Localization;

public sealed class LanguageOption
{
    public LanguageOption(string code, string displayName)
    {
        Code = code;
        DisplayName = displayName;
    }

    public string Code { get; }

    public string DisplayName { get; }
}

public static class LocalizationService
{
    private static readonly ConditionalWeakTable<DependencyObject, OriginalValues> Originals = new();

    private static readonly LanguageOption[] SupportedLanguages =
    {
        new("en", "English"),
        new("cs", "Čeština"),
        new("fr", "Français"),
        new("de", "Deutsch"),
        new("it", "Italiano"),
        new("ja", "日本語"),
        new("ko", "한국어"),
        new("pl", "Polski"),
        new("pt-BR", "Português (Brasil)"),
        new("ru", "Русский"),
        new("zh-CN", "简体中文"),
        new("zh-TW", "繁體中文"),
        new("es", "Español")
    };

    private static readonly ResourceManager Resources = new(
        "InventorExport.UI.Localization.Strings",
        typeof(LocalizationService).Assembly);

    private static string _currentLanguage = "en";
    private static CultureInfo _resourceCulture = CultureInfo.GetCultureInfo("en");

    static LocalizationService()
    {
        EventManager.RegisterClassHandler(
            typeof(FrameworkElement),
            FrameworkElement.LoadedEvent,
            new RoutedEventHandler(OnElementLoaded),
            handledEventsToo: true);
    }

    public static event EventHandler? LanguageChanged;

    public static string CurrentLanguage => _currentLanguage;

    public static CultureInfo CurrentCulture => _resourceCulture;

    public static bool IsRightToLeft => _resourceCulture.TextInfo.IsRightToLeft;

    public static IReadOnlyList<LanguageOption> GetSupportedLanguages() => SupportedLanguages;

    public static IReadOnlyList<string> GetSupportedDisplayNames()
    {
        var names = new string[SupportedLanguages.Length];
        for (var index = 0; index < SupportedLanguages.Length; index++)
            names[index] = SupportedLanguages[index].DisplayName;
        return names;
    }

    public static LanguageOption GetLanguageOption(string? languageOrName)
    {
        var code = GetCode(languageOrName);
        foreach (var language in SupportedLanguages)
        {
            if (string.Equals(language.Code, code, StringComparison.OrdinalIgnoreCase))
                return language;
        }

        return SupportedLanguages[0];
    }

    public static string GetDisplayName(string? languageOrName) =>
        GetLanguageOption(languageOrName).DisplayName;

    public static string GetCode(string? languageOrName)
    {
        if (string.IsNullOrWhiteSpace(languageOrName))
            return "en";

        var normalized = languageOrName!.Trim().Replace('_', '-');
        foreach (var language in SupportedLanguages)
        {
            if (string.Equals(language.Code, normalized, StringComparison.OrdinalIgnoreCase) ||
                string.Equals(language.DisplayName, normalized, StringComparison.OrdinalIgnoreCase))
                return language.Code;
        }

        var lower = normalized.ToLowerInvariant();
        if (lower.StartsWith("zh-hk", StringComparison.Ordinal) ||
            lower.StartsWith("zh-mo", StringComparison.Ordinal) ||
            lower.StartsWith("zh-tw", StringComparison.Ordinal))
            return "zh-TW";

        var prefix = normalized.Split('-')[0];
        foreach (var language in SupportedLanguages)
        {
            if (string.Equals(language.Code.Split('-')[0], prefix, StringComparison.OrdinalIgnoreCase))
                return language.Code;
        }

        return "en";
    }

    public static string DetectSystemLanguage()
    {
        try
        {
            return GetCode(CultureInfo.CurrentUICulture.Name);
        }
        catch
        {
            return "en";
        }
    }

    public static string DetectInventorLanguage(string? inventorLanguage)
    {
        if (string.IsNullOrWhiteSpace(inventorLanguage))
            return DetectSystemLanguage();
        return GetCode(inventorLanguage);
    }

    public static void SetLanguage(string? language)
    {
        var code = GetCode(language);
        if (string.Equals(code, _currentLanguage, StringComparison.OrdinalIgnoreCase) &&
            string.Equals(_resourceCulture.Name, code, StringComparison.OrdinalIgnoreCase))
            return;

        _currentLanguage = code;
        _resourceCulture = CultureInfo.GetCultureInfo(code);

        var application = Application.Current;
        if (application is not null)
        {
            foreach (Window window in application.Windows)
                Apply(window);
        }

        LanguageChanged?.Invoke(null, EventArgs.Empty);
    }

    public static string Translate(string? text)
    {
        if (string.IsNullOrEmpty(text))
            return string.Empty;
        return Resources.GetString(text, _resourceCulture) ?? text!;
    }

    public static string Format(string format, params object?[] arguments)
    {
        var translated = Translate(format);
        try
        {
            return string.Format(_resourceCulture, translated, arguments);
        }
        catch (FormatException)
        {
            return translated;
        }
    }

    public static void Apply(Window window)
    {
        if (window is null)
            return;

        window.Title = Translate(GetOriginal(window, Window.TitleProperty, window.Title));
        window.FlowDirection = IsRightToLeft ? FlowDirection.RightToLeft : FlowDirection.LeftToRight;
        ApplyVisual(window);
    }

    private static void OnElementLoaded(object sender, RoutedEventArgs e)
    {
        if (sender is not DependencyObject element)
            return;

        if (element is Window window)
            window.Title = Translate(GetOriginal(window, Window.TitleProperty, window.Title));

        ApplyVisual(element);
    }

    private static void ApplyVisual(DependencyObject root)
    {
        var count = VisualTreeHelper.GetChildrenCount(root);
        for (var index = 0; index < count; index++)
        {
            var child = VisualTreeHelper.GetChild(root, index);
            switch (child)
            {
                case TextBlock text when !BindingOperations.IsDataBound(text, TextBlock.TextProperty):
                    text.Text = Translate(GetOriginal(text, TextBlock.TextProperty, text.Text));
                    break;
                case ContentControl content when child is not ComboBoxItem &&
                                             content.Content is string &&
                                             !BindingOperations.IsDataBound(content, ContentControl.ContentProperty):
                    content.Content = Translate(GetOriginal(content, ContentControl.ContentProperty, (string)content.Content));
                    break;
                case HeaderedContentControl headered when headered.Header is string &&
                                                       !BindingOperations.IsDataBound(headered, HeaderedContentControl.HeaderProperty):
                    headered.Header = Translate(GetOriginal(headered, HeaderedContentControl.HeaderProperty, (string)headered.Header));
                    break;
                case MenuItem menu when menu.Header is string &&
                                     !BindingOperations.IsDataBound(menu, MenuItem.HeaderProperty):
                    menu.Header = Translate(GetOriginal(menu, MenuItem.HeaderProperty, (string)menu.Header));
                    break;
                case DataGridColumnHeader header when !BindingOperations.IsDataBound(header, HeaderedContentControl.HeaderProperty):
                    header.Content = Translate(GetOriginal(header, ContentControl.ContentProperty, header.Content as string));
                    break;
            }

            if (child is FrameworkElement element)
            {
                if (element.ToolTip is string tooltip)
                    element.ToolTip = Translate(GetOriginal(element, FrameworkElement.ToolTipProperty, tooltip));
                TranslateAutomationName(element);
            }

            ApplyVisual(child);
        }
    }

    private static void TranslateAutomationName(FrameworkElement element)
    {
        var binding = BindingOperations.GetBindingExpression(element, AutomationProperties.NameProperty);
        if (binding is not null)
            return;

        var name = AutomationProperties.GetName(element);
        if (string.IsNullOrEmpty(name))
            return;

        AutomationProperties.SetName(
            element,
            Translate(GetOriginal(element, AutomationProperties.NameProperty, name)));
    }

    private static string GetOriginal(DependencyObject element, DependencyProperty property, string? current)
    {
        var values = Originals.GetValue(element, static _ => new OriginalValues());
        var key = property.GlobalIndex;
        if (values.Values.TryGetValue(key, out var original))
            return original;

        original = current ?? string.Empty;
        values.Values[key] = original;
        return original;
    }

    private sealed class OriginalValues
    {
        public Dictionary<int, string> Values { get; } = new();
    }
}
