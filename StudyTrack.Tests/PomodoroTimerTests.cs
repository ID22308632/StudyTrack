using StudyTrack.Helpers;

namespace StudyTrack.Tests;

public class PomodoroTimerTests
{
    [Fact]
    public void NewTimer_IsStoppedWithTwentyFiveMinutesOfWorkAndFiveMinutesOfBreak()
    {
        var timer = new PomodoroTimer();

        Assert.Equal(25, timer.WorkMinutes);
        Assert.Equal(5, timer.BreakMinutes);
        Assert.Equal(PomodoroMode.Work, timer.Mode);
        Assert.Equal(25 * 60, timer.RemainingSeconds);
        Assert.False(timer.IsRunning);
    }

    [Fact]
    public void Start_EnablesOneSecondTicksWithoutRestartingAnActiveCountdown()
    {
        var timer = new PomodoroTimer(workMinutes: 1);

        timer.Start();
        timer.Tick();
        timer.Start();

        Assert.True(timer.IsRunning);
        Assert.Equal(59, timer.RemainingSeconds);
    }

    [Fact]
    public void Pause_IgnoresTicksUntilResumedFromTheSameSecond()
    {
        var timer = new PomodoroTimer(workMinutes: 1);
        timer.Start();
        timer.Tick();

        timer.Pause();
        timer.Pause();
        TickSeconds(timer, 10);

        Assert.False(timer.IsRunning);
        Assert.Equal(59, timer.RemainingSeconds);

        timer.Start();
        Assert.Equal(59, timer.RemainingSeconds);
        timer.Tick();
        Assert.Equal(58, timer.RemainingSeconds);
    }

    [Theory]
    [InlineData(1)]  // During work
    [InlineData(61)] // During the break
    public void Reset_StopsAndRestoresFullWorkTimeWithoutCompletingTheSession(int elapsedSeconds)
    {
        var timer = new PomodoroTimer(workMinutes: 1, breakMinutes: 2);
        timer.Start();
        TickSeconds(timer, elapsedSeconds);
        var completed = new List<PomodoroMode>();
        timer.SessionCompleted += completed.Add;

        timer.Reset();

        Assert.False(timer.IsRunning);
        Assert.Equal(PomodoroMode.Work, timer.Mode);
        Assert.Equal(60, timer.RemainingSeconds);
        Assert.Empty(completed);
    }

    [Fact]
    public void LastWorkTick_ReportsWorkOnceAndStartsTheFullBreakAutomatically()
    {
        var timer = new PomodoroTimer(workMinutes: 1, breakMinutes: 2);
        var completed = new List<PomodoroMode>();
        timer.SessionCompleted += completed.Add;
        timer.Start();
        TickSeconds(timer, 59);
        Assert.Equal(1, timer.RemainingSeconds);
        Assert.Empty(completed);

        timer.Tick();

        Assert.Equal(PomodoroMode.Work, Assert.Single(completed));
        Assert.Equal(PomodoroMode.Break, timer.Mode);
        Assert.True(timer.IsRunning);
        Assert.Equal(120, timer.RemainingSeconds);
    }

    [Fact]
    public void LastBreakTick_ReportsBreakOnceAndWaitsForStartBeforeTheNextRound()
    {
        var timer = new PomodoroTimer(workMinutes: 2, breakMinutes: 1);
        var completed = new List<PomodoroMode>();
        timer.SessionCompleted += completed.Add;
        timer.Start();
        TickSeconds(timer, 120 + 59);
        Assert.Equal(1, timer.RemainingSeconds);
        Assert.Equal(PomodoroMode.Work, Assert.Single(completed));

        timer.Tick();

        Assert.Equal(new[] { PomodoroMode.Work, PomodoroMode.Break }, completed);
        Assert.Equal(PomodoroMode.Work, timer.Mode);
        Assert.False(timer.IsRunning);
        Assert.Equal(120, timer.RemainingSeconds);

        TickSeconds(timer, 125);
        Assert.Equal(120, timer.RemainingSeconds);
        Assert.Equal(new[] { PomodoroMode.Work, PomodoroMode.Break }, completed);

        timer.Start();
        timer.Tick();
        Assert.Equal(PomodoroMode.Work, timer.Mode);
        Assert.Equal(119, timer.RemainingSeconds);
    }

    [Theory]
    [InlineData(1)]
    [InlineData(600)]
    public void StoppedTimer_AcceptsBothDurationLimits(int minutes)
    {
        var timer = new PomodoroTimer();

        timer.WorkMinutes = minutes;
        timer.BreakMinutes = minutes;

        Assert.Equal(minutes, timer.WorkMinutes);
        Assert.Equal(minutes, timer.BreakMinutes);
        Assert.Equal(minutes * 60, timer.RemainingSeconds);
    }

    [Theory]
    [InlineData(0, 5)]
    [InlineData(-1, 5)]
    [InlineData(601, 5)]
    [InlineData(25, 0)]
    [InlineData(25, -1)]
    [InlineData(25, 601)]
    public void Constructor_RejectsOutOfRangeDurations(int workMinutes, int breakMinutes)
    {
        Assert.Throws<ValidationException>(() => new PomodoroTimer(workMinutes, breakMinutes));
    }

    [Fact]
    public void PausedTimer_InvalidDurationsLeaveSettingsAndProgressUnchanged()
    {
        var timer = new PomodoroTimer(workMinutes: 1, breakMinutes: 2);
        timer.Start();
        timer.Tick();
        timer.Pause();

        Assert.Throws<ValidationException>(() => timer.WorkMinutes = 0);
        Assert.Throws<ValidationException>(() => timer.BreakMinutes = 601);
        Assert.Equal(1, timer.WorkMinutes);
        Assert.Equal(2, timer.BreakMinutes);
        Assert.Equal(59, timer.RemainingSeconds);
    }

    [Fact]
    public void RunningTimer_RejectsDurationChangesWithoutLosingProgress()
    {
        var timer = new PomodoroTimer(workMinutes: 1, breakMinutes: 2);
        timer.Start();
        timer.Tick();

        Assert.Throws<ValidationException>(() => timer.WorkMinutes = 3);
        Assert.Throws<ValidationException>(() => timer.BreakMinutes = 4);
        Assert.Equal(1, timer.WorkMinutes);
        Assert.Equal(2, timer.BreakMinutes);
        Assert.Equal(59, timer.RemainingSeconds);
        Assert.True(timer.IsRunning);
    }

    [Fact]
    public void PausedWork_OnlyChangingWorkLengthResetsTheCountdown()
    {
        var timer = new PomodoroTimer(workMinutes: 1);
        timer.Start();
        timer.Tick();
        timer.Pause();

        timer.BreakMinutes = 2;
        Assert.Equal(59, timer.RemainingSeconds);

        timer.WorkMinutes = 3;
        Assert.Equal(180, timer.RemainingSeconds);
        Assert.False(timer.IsRunning);
    }

    [Fact]
    public void PausedBreak_OnlyChangingBreakLengthResetsTheCountdown()
    {
        var timer = new PomodoroTimer(workMinutes: 1, breakMinutes: 2);
        timer.Start();
        TickSeconds(timer, 61);
        timer.Pause();

        timer.WorkMinutes = 3;
        Assert.Equal(119, timer.RemainingSeconds);

        timer.BreakMinutes = 4;
        Assert.Equal(240, timer.RemainingSeconds);
        Assert.Equal(PomodoroMode.Break, timer.Mode);
        Assert.False(timer.IsRunning);
    }

    // Each Tick simulates one second without waiting for a real clock.
    private static void TickSeconds(PomodoroTimer timer, int seconds)
    {
        for (int i = 0; i < seconds; i++)
        {
            timer.Tick();
            Assert.True(timer.RemainingSeconds >= 0);
        }
    }

    [Fact]
    public void ProgressPercent_GrowsAsTheRoundRunsAndRestartsForTheBreak()
    {
        var timer = new PomodoroTimer(workMinutes: 1, breakMinutes: 2);
        Assert.Equal(0, timer.ProgressPercent);

        timer.Start();
        for (int second = 0; second < 30; second++) timer.Tick();
        Assert.Equal(50, timer.ProgressPercent);

        for (int second = 0; second < 30; second++) timer.Tick();
        Assert.Equal(PomodoroMode.Break, timer.Mode);
        Assert.Equal(0, timer.ProgressPercent);

        for (int second = 0; second < 30; second++) timer.Tick();
        Assert.Equal(25, timer.ProgressPercent);
    }
}
