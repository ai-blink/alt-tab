using Switchboard.Native;

namespace Switchboard.Tests;

public sealed class AltTabHookActivityTests
{
    [Fact]
    public void A_hook_that_was_never_called_is_reported_as_such()
    {
        var activity = new AltTabHookActivity(startedAtMs: 1_000);

        Assert.Equal("hook-activity age=500ms last-key=none last-tab=none", activity.Describe(1_500));
    }

    [Fact]
    public void Keys_seen_without_a_tab_are_told_apart_from_a_silent_hook()
    {
        var activity = new AltTabHookActivity(startedAtMs: 0);
        activity.RecordKeyEvent(980);

        Assert.Equal("hook-activity age=1000ms last-key=20ms last-tab=none", activity.Describe(1_000));
    }

    [Fact]
    public void The_last_tab_press_reports_the_filter_decision_and_its_source()
    {
        var activity = new AltTabHookActivity(startedAtMs: 0);
        activity.RecordKeyEvent(900);
        activity.RecordTabPress(AltTabKeyAction.PassThrough, isInjected: true, 900);
        activity.RecordKeyEvent(950);

        Assert.Equal(
            "hook-activity age=1000ms last-key=50ms last-tab=100ms(PassThrough,injected=True)",
            activity.Describe(1_000));
    }
}
