using System.Globalization;
using System.IO;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Media;
using System.Xml.Linq;
using Switchboard.Core.Services;

namespace Switchboard.Tests;

// Checks the markup as text, so no window is created.
public sealed class OverlayMarkupTests
{
    private static readonly XNamespace Presentation = "http://schemas.microsoft.com/winfx/2006/xaml/presentation";
    private static readonly XNamespace Xaml = "http://schemas.microsoft.com/winfx/2006/xaml";

    [Theory]
    [InlineData("ko")]
    [InlineData("en")]
    [InlineData("ja")]
    [InlineData("zh-Hans")]
    public void Search_hint_fits_at_the_minimum_overlay_width(string language)
    {
        var strings = LoadStrings(language);
        var searchGrid = SearchBox().Parent!;
        var headerGrid = searchGrid.Ancestors(Presentation + "Grid").First();
        var hint = searchGrid.Elements(Presentation + "TextBlock")
            .Select(element => ResourceKey((string?)element.Attribute("Text")))
            .OfType<string>()
            .Single();

        // Outer margin, shell border and header padding around the header row.
        var headerWidth = SwitcherLayoutCalculator.MinimumLayoutWidth - 36 - 2 - 32;
        // Search box margin, border, padding and the hint's own left margin.
        const double searchChrome = 14 + 2 + 24 + 3;
        var available = headerWidth - FixedColumnWidth(headerGrid) - ToolsWidth(strings) -
            searchChrome - FixedColumnWidth(searchGrid);

        Assert.True(
            TextWidth(strings[hint], 15, FontWeights.Normal) <= available,
            $"'{strings[hint]}' needs {TextWidth(strings[hint], 15, FontWeights.Normal):0}px but only {available:0}px is free.");
    }

    [Theory]
    [InlineData("MainWindow.xaml")]
    [InlineData("SettingsWindow.xaml")]
    public void Every_control_has_a_translated_accessible_name(string file)
    {
        var markup = LoadMarkup(file);
        var controls = markup.Descendants()
            .Where(element => element.Name.LocalName is "Button" or "ToggleButton" or "RadioButton" or "CheckBox" or "ComboBox" or "TextBox")
            .ToList();
        var unnamed = controls
            .Where(element =>
                AccessibleNameKey(markup, element) is null &&
                // Text content doubles as the name; percentages read the same in every language.
                ResourceKey((string?)element.Attribute("Content")) is null &&
                !Regex.IsMatch((string?)element.Attribute("Content") ?? "", @"^\d+%$"))
            .Select(element => element.ToString(SaveOptions.DisableFormatting)[..Math.Min(160, element.ToString(SaveOptions.DisableFormatting).Length)]);

        Assert.NotEmpty(controls);
        Assert.Empty(unnamed);
    }

    [Fact]
    public void Window_cards_are_announced_by_window_title()
    {
        var markup = LoadMarkup("MainWindow.xaml");

        Assert.Equal("{Binding Title}", StyleSetter(markup, "WindowCardItemStyle", "AutomationProperties.Name"));
    }

    [Fact]
    public void Settings_window_relies_on_its_title_bar_for_the_close_button()
    {
        var markup = LoadMarkup("SettingsWindow.xaml");

        Assert.Null(markup.Root!.Attribute("WindowStyle"));
        Assert.DoesNotContain(
            markup.Descendants(Presentation + "Button"),
            button => button.Attribute("IsCancel") is not null || (string?)button.Attribute("Content") == "×");
    }

    private static string? AccessibleNameKey(XDocument markup, XElement element)
    {
        var name = (string?)element.Attribute("AutomationProperties.Name");
        var style = Regex.Match((string?)element.Attribute("Style") ?? "", @"^\{StaticResource (\w+)\}$");

        return ResourceKey(name ?? (style.Success ? StyleSetter(markup, style.Groups[1].Value, "AutomationProperties.Name") : null));
    }

    private static string? StyleSetter(XDocument markup, string styleKey, string property) =>
        (string?)markup.Descendants(Presentation + "Style")
            .Single(style => (string?)style.Attribute(Xaml + "Key") == styleKey)
            .Elements(Presentation + "Setter")
            .SingleOrDefault(setter => (string?)setter.Attribute("Property") == property)
            ?.Attribute("Value");

    private static double ToolsWidth(IReadOnlyDictionary<string, string> strings)
    {
        var views = new[] { "Main.View.Grid", "Main.View.Compact", "Main.View.List" }
            .Sum(key => Math.Max(56, TextWidth(strings[key], 13, FontWeights.SemiBold) + 28) + 4);
        var sort = strings.Where(pair => pair.Key.StartsWith("Main.Sort.", StringComparison.Ordinal))
            .Max(pair => TextWidth(
                string.Format(CultureInfo.InvariantCulture, strings["Main.SortButton"], pair.Value),
                13,
                FontWeights.SemiBold));

        // View switcher chrome, sort button chrome with its chevron, then four 40px buttons with three gaps.
        return views + 14 + sort + 58 + 190;
    }

    private static double FixedColumnWidth(XElement grid) =>
        grid.Element(Presentation + "Grid.ColumnDefinitions")!
            .Elements()
            .Sum(column => double.TryParse((string?)column.Attribute("Width"), CultureInfo.InvariantCulture, out var width)
                ? width
                : 0);

    private static double TextWidth(string text, double fontSize, FontWeight weight) =>
        new FormattedText(
            text,
            CultureInfo.InvariantCulture,
            System.Windows.FlowDirection.LeftToRight,
            new Typeface(
                new System.Windows.Media.FontFamily("Segoe UI Variable Text, Segoe UI"),
                FontStyles.Normal,
                weight,
                FontStretches.Normal),
            fontSize,
            System.Windows.Media.Brushes.Black,
            pixelsPerDip: 1).WidthIncludingTrailingWhitespace;

    private static XElement SearchBox() =>
        LoadMarkup("MainWindow.xaml")
            .Descendants(Presentation + "TextBox")
            .Single(element => ((string?)element.Attribute("Text"))?.Contains("SearchText", StringComparison.Ordinal) == true);

    private static string? ResourceKey(string? value) =>
        value is not null && Regex.Match(value, @"^\{DynamicResource ([\w.]+)\}$") is { Success: true } match
            ? match.Groups[1].Value
            : null;

    private static Dictionary<string, string> LoadStrings(string language) =>
        LoadMarkup(Path.Combine("Localization", $"Strings.{language}.xaml"))
            .Root!
            .Elements()
            .ToDictionary(element => (string)element.Attribute(Xaml + "Key")!, element => element.Value);

    private static XDocument LoadMarkup(string relativePath) =>
        XDocument.Load(Path.Combine(LocalizationTests.AppSourceDirectory(), relativePath));
}
