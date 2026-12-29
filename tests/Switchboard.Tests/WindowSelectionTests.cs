using Switchboard.Core.Models;
using Switchboard.Core.Services;

namespace Switchboard.Tests;

public sealed class WindowSelectionTests
{
    [Fact]
    public void Move_cycles_forward_and_backward()
    {
        var windows = CreateWindows();

        Assert.Equal("second", WindowSelection.Move(windows, windows[0], 1)?.Id);
        Assert.Equal("third", WindowSelection.Move(windows, windows[0], -1)?.Id);
    }

    [Fact]
    public void EnsureVisible_keeps_matching_window_by_id()
    {
        var windows = CreateWindows();
        var staleSelection = windows[1] with { Title = "Old title" };

        var selectedWindow = WindowSelection.EnsureVisible(windows, staleSelection);

        Assert.Same(windows[1], selectedWindow);
    }

    [Fact]
    public void PickOnOpen_selects_the_most_recent_window_other_than_the_active_one()
    {
        var windows = CreateRankedWindows();

        Assert.Equal("previous", WindowSelection.PickOnOpen(windows)?.Id);
        // The list order follows the chosen sort mode, so position must not matter.
        Assert.Equal("previous", WindowSelection.PickOnOpen(windows.Reverse().ToArray())?.Id);
    }

    [Fact]
    public void PickOnOpen_selects_the_only_window_even_when_it_is_active()
    {
        var active = CreateRankedWindows().Where(window => window.IsActive).ToArray();

        Assert.Equal("active", WindowSelection.PickOnOpen(active)?.Id);
        Assert.Null(WindowSelection.PickOnOpen([]));
    }

    [Fact]
    public void PickOnOpen_selects_the_last_used_window_when_none_is_active()
    {
        // Opening from the tray leaves the taskbar in front, so no listed window is active.
        var windows = CreateRankedWindows().Select(window => window with { IsActive = false }).ToArray();

        Assert.Equal("active", WindowSelection.PickOnOpen(windows)?.Id);
    }

    [Fact]
    public void PickOnOpen_skips_always_on_top_windows_unless_nothing_else_is_left()
    {
        // Topmost windows lead the z-order whether or not they were used recently.
        var windows = CreateRankedWindows();
        var topmost = windows[0] with
        {
            Id = "topmost",
            IsActive = false,
            IsTopmost = true,
            LastActivatedAt = windows[0].LastActivatedAt.AddMilliseconds(1)
        };

        Assert.Equal("previous", WindowSelection.PickOnOpen([topmost, .. windows])?.Id);
        Assert.Equal("topmost", WindowSelection.PickOnOpen([topmost, windows[0]])?.Id);
    }

    private static WindowSnapshot[] CreateRankedWindows()
    {
        var now = DateTimeOffset.UtcNow;

        return
        [
            new("active", 1, "Editor", "Project", "Primary", "CODE", "#111111", true, false, now),
            new("previous", 2, "Browser", "Reference", "Primary", "WEB", "#222222", false, false, now.AddMilliseconds(-1)),
            new("oldest", 3, "Terminal", "Build", "Primary", "TERM", "#333333", false, false, now.AddMilliseconds(-2))
        ];
    }

    private static WindowSnapshot[] CreateWindows()
    {
        var now = DateTimeOffset.UtcNow;

        return
        [
            new("first", 1, "Editor", "Project", "Primary", "CODE", "#111111", false, false, now),
            new("second", 2, "Browser", "Reference", "Primary", "WEB", "#222222", false, false, now),
            new("third", 3, "Terminal", "Build", "Primary", "TERM", "#333333", false, false, now)
        ];
    }
}
