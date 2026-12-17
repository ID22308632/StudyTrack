using System.Drawing;
using StudyTrack.Helpers;
using StudyTrack.Models;

namespace StudyTrack.Tests;

public class CourseDisplayTests
{
    // A simple stand-in for text measurement: every character is 10 pixels wide.
    private static int TenPerChar(string text) => text.Length * 10;

    [Theory]
    [InlineData("CS101", "Programming", "CS101")]
    [InlineData("  CS101  ", "Programming", "CS101")]
    [InlineData("", "Seminar", "Seminar")]
    [InlineData("   ", "  Seminar  ", "Seminar")]
    [InlineData("", "", "Course")]
    public void ShortLabel_UsesCodeAndFallsBackToName(string code, string name, string expected)
    {
        var course = new Course { Code = code, Name = name };

        Assert.Equal(expected, CourseDisplay.GetShortLabel(course));
        Assert.Equal(!string.IsNullOrWhiteSpace(code), CourseDisplay.HasCode(course));
    }

    [Fact]
    public void FitText_LeavesTextThatFitsUnchanged()
    {
        Assert.Equal("CS101", CourseDisplay.FitText("CS101", 50, TenPerChar));
    }

    [Fact]
    public void FitText_ShortensLongTextWithEllipsisWithinTheWidth()
    {
        string fitted = CourseDisplay.FitText("CMPE-4XX-LONGCODE", 80, TenPerChar);

        Assert.Equal("CMPE-4X\u2026", fitted);
        Assert.True(TenPerChar(fitted) <= 80);
    }

    [Fact]
    public void FitText_DoesNotLeaveASpaceBeforeTheEllipsis()
    {
        Assert.Equal("Data\u2026", CourseDisplay.FitText("Data Systems", 50, TenPerChar));
    }

    [Theory]
    [InlineData(5)]
    [InlineData(0)]
    [InlineData(-10)]
    public void FitText_TooNarrowForAnyLetterReturnsOnlyEllipsis(int width)
    {
        Assert.Equal("\u2026", CourseDisplay.FitText("CS101", width, TenPerChar));
    }

    [Fact]
    public void FitText_EmptyTextStaysEmpty()
    {
        Assert.Equal("", CourseDisplay.FitText("", 0, TenPerChar));
    }

    [Theory]
    [InlineData("#3B82F6", 0x3B, 0x82, 0xF6)]
    [InlineData(" #10b981 ", 0x10, 0xB9, 0x81)]
    public void ParseColor_ReadsHexColours(string hex, int r, int g, int b)
    {
        Color color = CourseDisplay.ParseColor(hex);

        Assert.Equal((r, g, b), (color.R, color.G, color.B));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("not a colour")]
    public void ParseColor_BlankOrInvalidBecomesGrey(string? hex)
    {
        Assert.Equal(Color.Gray, CourseDisplay.ParseColor(hex));
    }

    [Theory]
    [InlineData(700, 320, 20, 330)]   // two columns of the minimum width plus spare space
    [InlineData(880, 320, 20, 420)]   // two columns stretched to share the width
    [InlineData(1020, 320, 20, 320)]  // three columns
    [InlineData(300, 320, 20, 320)]   // too narrow: one column, never below the minimum
    public void CardWidth_FitsAsManyColumnsAsPossible(int available, int minimum, int margin, int expected)
    {
        int width = CourseDisplay.GetCardWidth(available, minimum, margin);

        Assert.Equal(expected, width);
        Assert.True(width >= minimum);
    }
}
