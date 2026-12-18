using System.Globalization;
using StudyTrack.Helpers;

namespace StudyTrack.Tests;

public class StudyDisplayTests
{
    private static readonly CultureInfo English = CultureInfo.GetCultureInfo("en-GB");

    [Theory]
    [InlineData(0, "0 min")]
    [InlineData(45, "45 min")]
    [InlineData(60, "1 h")]
    [InlineData(80, "1 h 20 min")]
    [InlineData(190, "3 h 10 min")]
    public void FormatDuration_UsesMinutesThenHours(int minutes, string expected)
    {
        Assert.Equal(expected, StudyDisplay.FormatDuration(minutes));
    }

    [Fact]
    public void FormatDuration_NegativeMinutesShowAsZero()
    {
        Assert.Equal("0 min", StudyDisplay.FormatDuration(-5));
    }

    [Fact]
    public void FormatSessionTime_SameDayAndPreviousDayUseWords()
    {
        DateTime now = new DateTime(2026, 12, 18, 21, 0, 0);

        Assert.Equal("Today 09:00", StudyDisplay.FormatSessionTime(new DateTime(2026, 12, 18, 9, 0, 0), now, English));
        Assert.Equal("Yesterday 19:30", StudyDisplay.FormatSessionTime(new DateTime(2026, 12, 17, 19, 30, 0), now, English));
    }

    [Fact]
    public void FormatSessionTime_ThisWeekUsesTheDayName()
    {
        DateTime now = new DateTime(2026, 12, 18, 21, 0, 0); // a Friday

        Assert.Equal("Mon 14:00", StudyDisplay.FormatSessionTime(new DateTime(2026, 12, 14, 14, 0, 0), now, English));
    }

    [Fact]
    public void FormatSessionTime_OlderSessionsUseTheDateAndAddTheYearWhenItDiffers()
    {
        DateTime now = new DateTime(2026, 12, 18, 21, 0, 0);

        Assert.Equal("1 Dec 10:15", StudyDisplay.FormatSessionTime(new DateTime(2026, 12, 1, 10, 15, 0), now, English));
        Assert.Equal("30 Dec 2025 08:00", StudyDisplay.FormatSessionTime(new DateTime(2025, 12, 30, 8, 0, 0), now, English));
    }

    [Fact]
    public void GetTimerCaption_NamesTheRoundAndItsLength()
    {
        Assert.Equal("Focus · 25 min", StudyDisplay.GetTimerCaption(PomodoroMode.Work, 25, 5));
        Assert.Equal("Break · 5 min", StudyDisplay.GetTimerCaption(PomodoroMode.Break, 25, 5));
        Assert.Equal("Focus · 1 h 30 min", StudyDisplay.GetTimerCaption(PomodoroMode.Work, 90, 5));
    }
}
