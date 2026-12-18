using System.Globalization;
using StudyTrack.Helpers;

namespace StudyTrack.Tests;

public class GradeDisplayTests
{
    [Fact]
    public void FormatAverage_NoWeightedGradesShowsADash()
    {
        Assert.Equal("\u2014", GradeDisplay.FormatAverage(null));
    }

    [Theory]
    [InlineData(86.5, "86.5%")]
    [InlineData(0, "0%")]
    [InlineData(81.666, "81.67%")]
    public void FormatAverage_RealAverageIncludingARealZeroShowsPercent(double average, string expected)
    {
        var previous = CultureInfo.CurrentCulture;
        try
        {
            CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
            Assert.Equal(expected, GradeDisplay.FormatAverage(average));
        }
        finally
        {
            CultureInfo.CurrentCulture = previous;
        }
    }

    [Theory]
    [InlineData(0, null, "No grades yet")]
    [InlineData(2, null, "Grade average: \u2014")]
    [InlineData(2, 81.666, "Grade average: 81.7%")]
    public void FormatCardAverage_DistinguishesNoGradesNoWeightAndAverage(int count, double? average, string expected)
    {
        var previous = CultureInfo.CurrentCulture;
        try
        {
            CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
            Assert.Equal(expected, GradeDisplay.FormatCardAverage(count, average));
        }
        finally
        {
            CultureInfo.CurrentCulture = previous;
        }
    }

    [Fact]
    public void GetAverageRing_ExplainsAnEmptyCourseAndMissingWeights()
    {
        Assert.Equal(("—", "No grades yet", 0), GradeDisplay.GetAverageRing(0, null));
        Assert.Equal(("—", "No weights yet", 0), GradeDisplay.GetAverageRing(2, null));
    }

    [Fact]
    public void GetAverageRing_ShowsTheAverageAndFillsTheRingToMatch()
    {
        var previous = CultureInfo.CurrentCulture;
        try
        {
            CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
            Assert.Equal(("80.8%", "average so far", 81), GradeDisplay.GetAverageRing(3, 80.83));
            // A bonus above 100% still shows the real number, but the ring stops at full.
            Assert.Equal(("104%", "average so far", 100), GradeDisplay.GetAverageRing(1, 104));
        }
        finally
        {
            CultureInfo.CurrentCulture = previous;
        }
    }

    [Fact]
    public void FormatGpa_UsesTwoDecimals()
    {
        var previous = CultureInfo.CurrentCulture;
        try
        {
            CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
            Assert.Equal("Estimated GPA 3.40", GradeDisplay.FormatGpa(3.4));
        }
        finally
        {
            CultureInfo.CurrentCulture = previous;
        }
    }
}
