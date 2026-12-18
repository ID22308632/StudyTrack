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

    /// <summary>
    /// What the average ring on the Grades page shows: the big text, the caption under it,
    /// and how full the ring is (0 to 100).
    /// </summary>
    public static (string Center, string Caption, int Value) GetAverageRing(int gradeCount, double? weightedAverage)
    {
        if (gradeCount == 0) return (NoValue, "No grades yet", 0);
        if (!weightedAverage.HasValue) return (NoValue, "No weights yet", 0);

        int value = (int)Math.Round(Math.Clamp(weightedAverage.Value, 0, 100));
        return (FormatAverage(weightedAverage, "0.#"), "average so far", value);
    }

    /// <summary>"Estimated GPA 3.40" for the badge at the top of the Grades page.</summary>
    public static string FormatGpa(double gpa) => $"Estimated GPA {gpa:0.00}";
}
