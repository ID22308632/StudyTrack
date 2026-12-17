namespace StudyTrack.Helpers;

/// <summary>
/// Turns grade averages into the text shown on the Grades page and the course cards.
/// </summary>
public static class GradeDisplay
{
    public const string NoValue = "\u2014";

    /// <summary>
    /// "86.5%" for a weighted average, or "—" when no grade has a positive weight yet.
    /// </summary>
    public static string FormatAverage(double? weightedAverage, string numberFormat = "0.##")
    {
        return weightedAverage.HasValue ? weightedAverage.Value.ToString(numberFormat) + "%" : NoValue;
    }

    /// <summary>
    /// The course card line: "No grades yet", "Grade average: —" or "Grade average: 86.5%".
    /// </summary>
    public static string FormatCardAverage(int gradeCount, double? weightedAverage)
    {
        return gradeCount == 0
            ? "No grades yet"
            : "Grade average: " + FormatAverage(weightedAverage, "0.#");
    }
}
