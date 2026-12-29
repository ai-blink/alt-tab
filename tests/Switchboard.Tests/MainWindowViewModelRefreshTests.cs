using Switchboard.App;
using Switchboard.App.ViewModels;
using Switchboard.Core.Models;
using Switchboard.Core.Services;

namespace Switchboard.Tests;

public sealed class MainWindowViewModelRefreshTests
{
    [Fact]
    public void RefreshWindows_does_not_notify_when_only_poll_timestamp_changed()
    {
        var initial = CreateWindow("Project", DateTimeOffset.UtcNow);
        var catalog = new StubWindowCatalog([initial]);
        var viewModel = CreateViewModel(catalog);
        var visibleWindowsNotifications = 0;
        viewModel.PropertyChanged += (_, args) =>
        {
            if (args.PropertyName == nameof(MainWindowViewModel.VisibleWindows))
            {
                visibleWindowsNotifications++;
            }
        };
        catalog.Windows = [initial with { LastActivatedAt = initial.LastActivatedAt.AddSeconds(1) }];

        viewModel.RefreshWindows();

        Assert.Equal(0, visibleWindowsNotifications);
        Assert.Same(initial, viewModel.VisibleWindows[0]);
    }

    [Fact]
    public void RefreshWindows_notifies_when_window_presentation_changes()
    {
        var initial = CreateWindow("Project", DateTimeOffset.UtcNow);
        var catalog = new StubWindowCatalog([initial]);
        var viewModel = CreateViewModel(catalog);
        var visibleWindowsNotifications = 0;
        viewModel.PropertyChanged += (_, args) =>
        {
            if (args.PropertyName == nameof(MainWindowViewModel.VisibleWindows))
            {
                visibleWindowsNotifications++;
            }
        };
        catalog.Windows = [initial with { Title = "Renamed project" }];

        viewModel.RefreshWindows();

        Assert.Equal(1, visibleWindowsNotifications);
        Assert.Equal("Renamed project", viewModel.VisibleWindows[0].Title);
    }

    [Fact]
    public void Opening_again_selects_the_previous_window_instead_of_the_old_choice()
    {
        var catalog = new StubWindowCatalog(CreateRankedWindows("charmap", "notepad", "terminal"));
        var viewModel = CreateViewModel(catalog);
        viewModel.RefreshWindowsForOpening();
        Assert.Equal("notepad", viewModel.SelectedWindow?.Id);

        viewModel.SelectNextWindow();
        Assert.Equal("terminal", viewModel.SelectedWindow?.Id);
        catalog.Windows = CreateRankedWindows("terminal", "charmap", "notepad");
        viewModel.RefreshWindowsForOpening();

        Assert.Equal("charmap", viewModel.SelectedWindow?.Id);
    }

    [Fact]
    public void Opening_again_resets_the_selection_even_when_the_windows_did_not_change()
    {
        var viewModel = CreateViewModel(new StubWindowCatalog(CreateRankedWindows("charmap", "notepad", "terminal")));
        viewModel.SelectNextWindow();
        Assert.Equal("terminal", viewModel.SelectedWindow?.Id);

        viewModel.RefreshWindowsForOpening();

        Assert.Equal("notepad", viewModel.SelectedWindow?.Id);
    }

    [Fact]
    public void Refreshing_while_open_keeps_the_selection_the_user_moved_to()
    {
        var catalog = new StubWindowCatalog(CreateRankedWindows("charmap", "notepad", "terminal"));
        var viewModel = CreateViewModel(catalog);
        viewModel.RefreshWindowsForOpening();
        viewModel.SelectNextWindow();

        // Once the overlay is in front no listed window is active, and a new window may appear.
        catalog.Windows = CreateRankedWindows("new", "charmap", "notepad", "terminal")
            .Select(window => window with { IsActive = false })
            .ToArray();
        viewModel.RefreshWindows();

        Assert.Equal("terminal", viewModel.SelectedWindow?.Id);
    }

    [Theory]
    [InlineData(WindowSortMode.Recent)]
    [InlineData(WindowSortMode.App)]
    [InlineData(WindowSortMode.Monitor)]
    [InlineData(WindowSortMode.Title)]
    [InlineData(WindowSortMode.Favorites)]
    public void Opening_selects_the_previous_window_in_every_sort_mode(WindowSortMode sortMode)
    {
        var viewModel = CreateViewModel(new StubWindowCatalog(CreateRankedWindows("m-active", "z-previous", "a-oldest")));
        viewModel.SelectedSortMode = sortMode;

        viewModel.RefreshWindowsForOpening();

        Assert.Equal("z-previous", viewModel.SelectedWindow?.Id);
    }

    [Fact]
    public void Opening_with_a_search_left_in_place_selects_among_the_matching_windows()
    {
        var viewModel = CreateViewModel(new StubWindowCatalog(CreateRankedWindows("charmap", "notepad", "terminal")));
        viewModel.SearchText = "term";

        viewModel.RefreshWindowsForOpening();

        Assert.Equal("terminal", viewModel.SelectedWindow?.Id);
    }

    [Fact]
    public void CloseWindowCommand_requests_close_for_supplied_window()
    {
        var window = CreateWindow("Project", DateTimeOffset.UtcNow);
        var closer = new StubWindowCloser();
        var viewModel = CreateViewModel(new StubWindowCatalog([window]), closer);

        viewModel.CloseWindowCommand.Execute(window);

        Assert.Same(window, closer.ClosedWindow);
    }

    [Fact]
    public void Compact_overlay_preferences_are_loaded_and_saved()
    {
        var settingsStore = new StubSettingsStore(new UserSettings
        {
            IsCompactOverlayEnabled = true,
            CompactOverlayPlacement = OverlayPlacement.TopLeft
        });
        var viewModel = CreateViewModel(
            new StubWindowCatalog([CreateWindow("Project", DateTimeOffset.UtcNow)]),
            settingsStore: settingsStore);

        Assert.True(viewModel.IsCompactOverlayEnabled);
        Assert.Equal(OverlayPlacement.TopLeft, viewModel.SelectedCompactOverlayPlacement);

        viewModel.IsCompactOverlayEnabled = false;
        viewModel.SelectedCompactOverlayPlacement = OverlayPlacement.BottomRight;

        Assert.False(settingsStore.CurrentSettings.IsCompactOverlayEnabled);
        Assert.Equal(OverlayPlacement.BottomRight, settingsStore.CurrentSettings.CompactOverlayPlacement);
    }

    [Theory]
    [InlineData(OverlayScalePreset.Sixty, 0.6)]
    [InlineData(OverlayScalePreset.Seventy, 0.7)]
    [InlineData(OverlayScalePreset.Eighty, 0.8)]
    [InlineData(OverlayScalePreset.Hundred, 1.0)]
    [InlineData(OverlayScalePreset.OneTwentyFive, 1.25)]
    [InlineData(OverlayScalePreset.OneFifty, 1.5)]
    [InlineData(OverlayScalePreset.TwoHundred, 2.0)]
    public void Overlay_scale_presets_apply_to_the_entire_presentation(
        OverlayScalePreset preset,
        double expectedScale)
    {
        var viewModel = CreateViewModel(new StubWindowCatalog([CreateWindow("Project", DateTimeOffset.UtcNow)]));

        viewModel.SelectedOverlayScalePreset = preset;
        viewModel.IsCompactOverlayEnabled = false;
        var regularScale = viewModel.PresentationScale;
        viewModel.IsCompactOverlayEnabled = true;

        Assert.Equal(expectedScale, regularScale);
        Assert.Equal(expectedScale, viewModel.PresentationScale);
    }

    [Fact]
    public void Overlay_scale_options_include_compact_sixty_and_seventy_presets()
    {
        var viewModel = CreateViewModel(new StubWindowCatalog([CreateWindow("Project", DateTimeOffset.UtcNow)]));

        Assert.Equal(
            [
                OverlayScalePreset.Sixty,
                OverlayScalePreset.Seventy,
                OverlayScalePreset.Eighty,
                OverlayScalePreset.Hundred,
                OverlayScalePreset.OneTwentyFive,
                OverlayScalePreset.OneFifty,
                OverlayScalePreset.TwoHundred
            ],
            viewModel.OverlayScalePresets);
    }

    [Theory]
    [InlineData(OverlayScalePreset.Fifty, OverlayScalePreset.Sixty)]
    [InlineData(OverlayScalePreset.Ninety, OverlayScalePreset.Hundred)]
    [InlineData(OverlayScalePreset.OneTwenty, OverlayScalePreset.OneTwentyFive)]
    public void Legacy_overlay_scale_is_normalized_when_settings_are_loaded(
        OverlayScalePreset storedPreset,
        OverlayScalePreset expectedPreset)
    {
        var settingsStore = new StubSettingsStore(new UserSettings
        {
            SelectedOverlayScalePreset = storedPreset
        });

        var viewModel = CreateViewModel(
            new StubWindowCatalog([CreateWindow("Project", DateTimeOffset.UtcNow)]),
            settingsStore: settingsStore);

        Assert.Equal(expectedPreset, viewModel.SelectedOverlayScalePreset);
    }

    [Fact]
    public void Saved_overlay_position_is_loaded_and_saved()
    {
        var savedPosition = new OverlayPositionPreference
        {
            MonitorDeviceName = "DISPLAY2",
            Anchor = OverlayAnchor.BottomRight,
            OffsetX = -12,
            OffsetY = 8
        };
        var settingsStore = new StubSettingsStore(new UserSettings
        {
            SavedOverlayPosition = savedPosition
        });
        var viewModel = CreateViewModel(
            new StubWindowCatalog([CreateWindow("Project", DateTimeOffset.UtcNow)]),
            settingsStore: settingsStore);

        Assert.Equal(savedPosition, viewModel.SavedOverlayPosition);

        var updatedPosition = savedPosition with { Anchor = OverlayAnchor.TopLeft, OffsetX = 4 };
        viewModel.SavedOverlayPosition = updatedPosition;

        Assert.Equal(updatedPosition, settingsStore.CurrentSettings.SavedOverlayPosition);
    }

    [Theory]
    [InlineData(WindowTitleScalePreset.Eighty, 0.8, 8.8, 8.0, 9.6, 8.0, 7.2, 9.6)]
    [InlineData(WindowTitleScalePreset.Hundred, 1.0, 11.0, 10.0, 12.0, 10.0, 9.0, 12.0)]
    [InlineData(WindowTitleScalePreset.OneTwentyFive, 1.25, 13.75, 12.5, 15.0, 12.5, 11.25, 15.0)]
    [InlineData(WindowTitleScalePreset.OneFifty, 1.5, 16.5, 15.0, 18.0, 15.0, 13.5, 18.0)]
    public void Window_title_scale_applies_to_each_view_and_is_saved(
        WindowTitleScalePreset preset,
        double expectedScale,
        double expectedGridFontSize,
        double expectedCompactFontSize,
        double expectedListFontSize,
        double expectedGridAppFontSize,
        double expectedCompactAppFontSize,
        double expectedListAppFontSize)
    {
        var settingsStore = new StubSettingsStore();
        var viewModel = CreateViewModel(
            new StubWindowCatalog([CreateWindow("Project", DateTimeOffset.UtcNow)]),
            settingsStore: settingsStore);

        viewModel.SelectedWindowTitleScalePreset = preset;

        Assert.Equal(expectedScale, viewModel.TitleLabelScale, precision: 6);
        Assert.Equal(expectedGridFontSize, viewModel.GridTitleLabelFontSize, precision: 6);
        Assert.Equal(expectedCompactFontSize, viewModel.CompactTitleLabelFontSize, precision: 6);
        Assert.Equal(expectedListFontSize, viewModel.ListTitleLabelFontSize, precision: 6);
        Assert.Equal(expectedGridAppFontSize, viewModel.GridAppLabelFontSize, precision: 6);
        Assert.Equal(expectedCompactAppFontSize, viewModel.CompactAppLabelFontSize, precision: 6);
        Assert.Equal(expectedListAppFontSize, viewModel.ListAppLabelFontSize, precision: 6);
        Assert.Equal(preset, settingsStore.CurrentSettings.SelectedWindowTitleScalePreset);
    }

    [Fact]
    public void Window_title_scale_is_loaded_from_user_settings()
    {
        var viewModel = CreateViewModel(
            new StubWindowCatalog([CreateWindow("Project", DateTimeOffset.UtcNow)]),
            settingsStore: new StubSettingsStore(new UserSettings
            {
                SelectedWindowTitleScalePreset = WindowTitleScalePreset.OneTwentyFive
            }));

        Assert.Equal(WindowTitleScalePreset.OneTwentyFive, viewModel.SelectedWindowTitleScalePreset);
        Assert.Equal(13.75, viewModel.GridTitleLabelFontSize);
    }

    [Fact]
    public void App_name_length_is_loaded_from_and_saved_to_user_settings()
    {
        var settingsStore = new StubSettingsStore(new UserSettings { SelectedAppNameLengthPreset = AppNameLengthPreset.Seven });
        var viewModel = CreateViewModel(
            new StubWindowCatalog([CreateWindow("Project", DateTimeOffset.UtcNow)]),
            settingsStore: settingsStore);

        Assert.Equal(7, viewModel.AppNameMaxLength);

        viewModel.SelectedAppNameLengthPreset = AppNameLengthPreset.Five;

        Assert.Equal(5, viewModel.AppNameMaxLength);
        Assert.Equal(AppNameLengthPreset.Five, settingsStore.CurrentSettings.SelectedAppNameLengthPreset);
    }

    [Fact]
    public void Language_is_loaded_from_and_saved_to_user_settings()
    {
        var settingsStore = new StubSettingsStore(new UserSettings { SelectedLanguage = AppLanguage.English });
        var viewModel = CreateViewModel(
            new StubWindowCatalog([CreateWindow("Project", DateTimeOffset.UtcNow)]),
            settingsStore: settingsStore);

        Assert.Equal(AppLanguage.English, viewModel.SelectedLanguage);

        viewModel.SelectedLanguage = AppLanguage.Korean;

        Assert.Equal(AppLanguage.Korean, settingsStore.CurrentSettings.SelectedLanguage);
    }

    private static MainWindowViewModel CreateViewModel(
        IWindowCatalog catalog,
        IWindowCloser? closer = null,
        IUserSettingsStore? settingsStore = null) =>
        new(catalog, new StubWindowActivator(), closer ?? new StubWindowCloser(), settingsStore ?? new StubSettingsStore());

    // The first id is the active window; the rest follow from most to least recently used.
    private static WindowSnapshot[] CreateRankedWindows(params string[] ids)
    {
        var now = DateTimeOffset.UtcNow;

        return ids
            .Select((id, index) => new WindowSnapshot(
                id, id.GetHashCode(), id, id, "Primary", "APP", "#111111", index == 0, false, now.AddMilliseconds(-index)))
            .ToArray();
    }

    private static WindowSnapshot CreateWindow(string title, DateTimeOffset lastActivatedAt) =>
        new("editor", 1, "Editor", title, "Primary", "CODE", "#111111", true, false, lastActivatedAt);

    private sealed class StubWindowCatalog(IReadOnlyList<WindowSnapshot> windows) : IWindowCatalog
    {
        public IReadOnlyList<WindowSnapshot> Windows { get; set; } = windows;

        public IReadOnlyList<WindowSnapshot> GetOpenWindows() => Windows;
    }

    private sealed class StubWindowActivator : IWindowActivator
    {
        public bool TryActivate(WindowSnapshot window) => true;
    }

    private sealed class StubWindowCloser : IWindowCloser
    {
        public WindowSnapshot? ClosedWindow { get; private set; }

        public bool TryClose(WindowSnapshot window)
        {
            ClosedWindow = window;
            return true;
        }
    }

    private sealed class StubSettingsStore(UserSettings? settings = null) : IUserSettingsStore
    {
        public UserSettings CurrentSettings { get; private set; } = settings ?? new();

        public UserSettings Load() => CurrentSettings;

        public void Save(UserSettings settings) => CurrentSettings = settings;
    }
}
