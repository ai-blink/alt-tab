namespace Switchboard.Native;

// Records only when the keyboard hook last ran and how it judged the last Tab press, so a miss can be
// attributed: no recent key event = Windows did not call the hook; a recent key event without a recent
// Tab = the Tab reached Windows by another route; a recent PassThrough = the filter let it through.
// Never store which other keys were pressed.
public sealed class AltTabHookActivity(long startedAtMs)
{
    private long lastKeyEventMs = -1;
    private long lastTabPressMs = -1;
    private int lastTabAction;
    private int isLastTabInjected;

    // Runs inside the low-level hook: plain field writes only.
    public void RecordKeyEvent(long nowMs) => Volatile.Write(ref lastKeyEventMs, nowMs);

    public void RecordTabPress(AltTabKeyAction action, bool isInjected, long nowMs)
    {
        Volatile.Write(ref lastTabAction, (int)action);
        Volatile.Write(ref isLastTabInjected, isInjected ? 1 : 0);
        Volatile.Write(ref lastTabPressMs, nowMs);
    }

    public string Describe(long nowMs)
    {
        var tabPressMs = Volatile.Read(ref lastTabPressMs);
        var tab = tabPressMs < 0
            ? "none"
            : $"{nowMs - tabPressMs}ms({(AltTabKeyAction)Volatile.Read(ref lastTabAction)},injected={Volatile.Read(ref isLastTabInjected) == 1})";
        var keyEventMs = Volatile.Read(ref lastKeyEventMs);
        var key = keyEventMs < 0 ? "none" : $"{nowMs - keyEventMs}ms";

        return $"hook-activity age={nowMs - startedAtMs}ms last-key={key} last-tab={tab}";
    }
}
