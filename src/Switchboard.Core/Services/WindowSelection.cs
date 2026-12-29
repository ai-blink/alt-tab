using Switchboard.Core.Models;

namespace Switchboard.Core.Services;

public static class WindowSelection
{
    public static WindowSnapshot? EnsureVisible(
        IReadOnlyList<WindowSnapshot> windows,
        WindowSnapshot? selectedWindow)
    {
        if (windows.Count == 0)
        {
            return null;
        }

        if (selectedWindow is not null)
        {
            var matchingWindow = windows.FirstOrDefault(window => window.Id == selectedWindow.Id);

            if (matchingWindow is not null)
            {
                return matchingWindow;
            }
        }

        return windows[0];
    }

    // Like Windows Alt+Tab, a newly opened switcher points at the window used just before the active one.
    // Always-on-top windows lead the z-order LastActivatedAt comes from, so they say nothing about recent use.
    public static WindowSnapshot? PickOnOpen(IReadOnlyList<WindowSnapshot> windows)
    {
        var others = windows.Where(window => !window.IsActive).ToList();

        return others.Where(window => !window.IsTopmost).MaxBy(window => window.LastActivatedAt)
            ?? others.MaxBy(window => window.LastActivatedAt)
            ?? windows.FirstOrDefault();
    }

    public static WindowSnapshot? Move(
        IReadOnlyList<WindowSnapshot> windows,
        WindowSnapshot? selectedWindow,
        int offset)
    {
        if (windows.Count == 0)
        {
            return null;
        }

        var selectedIndex = FindSelectedIndex(windows, selectedWindow);

        if (selectedIndex < 0)
        {
            return offset < 0 ? windows[^1] : windows[0];
        }

        var nextIndex = (selectedIndex + offset) % windows.Count;

        if (nextIndex < 0)
        {
            nextIndex += windows.Count;
        }

        return windows[nextIndex];
    }

    private static int FindSelectedIndex(IReadOnlyList<WindowSnapshot> windows, WindowSnapshot? selectedWindow)
    {
        if (selectedWindow is null)
        {
            return -1;
        }

        for (var index = 0; index < windows.Count; index++)
        {
            if (windows[index].Id == selectedWindow.Id)
            {
                return index;
            }
        }

        return -1;
    }
}
