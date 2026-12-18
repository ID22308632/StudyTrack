using System.Diagnostics;
using StudyTrack.Models;

namespace StudyTrack.Helpers;

/// <summary>
/// Shared rules for showing a course: its colour, its short label and its colour marker.
/// Every page uses these so courses look the same everywhere.
/// </summary>
public static class CourseDisplay
{
    public const string Ellipsis = "\u2026";

    // The standard marker size in logical (100%) pixels. Controls scale it for the screen.
    public const int MarkerSize = 12;

    /// <summary>
    /// Reads a course colour such as "#3B82F6". A blank or invalid value becomes grey.
    /// </summary>
    public static Color ParseColor(string? colorHex)
    {
        try
        {
            if (!string.IsNullOrWhiteSpace(colorHex))
            {
                Color color = ColorTranslator.FromHtml(colorHex.Trim());
                if (!color.IsEmpty) return color;
            }
        }
        catch (Exception exception)
        {
            // A bad colour must never stop a page from showing its courses.
            Debug.WriteLine(exception);
        }

        return Color.Gray;
    }

    public static bool HasCode(Course course) => !string.IsNullOrWhiteSpace(course.Code);

    /// <summary>"1 credit" or "3 credits".</summary>
    public static string FormatCredits(int credits) => credits == 1 ? "1 credit" : $"{credits} credits";

    /// <summary>The instructor's name, or a short note when none was entered.</summary>
    public static string FormatInstructor(string? instructor)
    {
        return string.IsNullOrWhiteSpace(instructor) ? "No instructor added" : instructor.Trim();
    }

    /// <summary>"No assignments yet" or "1 of 4 assignments done", for a course card.</summary>
    public static string FormatAssignmentProgress(int completed, int total)
    {
        if (total <= 0) return "No assignments yet";
        completed = Math.Clamp(completed, 0, total);
        string noun = total == 1 ? "assignment" : "assignments";
        return $"{completed} of {total} {noun} done";
    }

    /// <summary>The share of a course's assignments that are done, from 0 to 100.</summary>
    public static double GetCompletionPercent(int completed, int total)
    {
        if (total <= 0) return 0;
        return Math.Clamp(completed, 0, total) * 100.0 / total;
    }

    /// <summary>
    /// The short text for charts and badges: the course code, or the name when the code is blank.
    /// </summary>
    public static string GetShortLabel(Course course)
    {
        if (HasCode(course)) return course.Code.Trim();
        if (!string.IsNullOrWhiteSpace(course.Name)) return course.Name.Trim();
        return "Course";
    }

    /// <summary>
    /// Shortens text with "…" until it fits. The caller supplies how wide a piece of text is,
    /// so the same rule works for labels and for drawn text.
    /// </summary>
    public static string FitText(string text, int maxWidth, Func<string, int> measureWidth)
    {
        if (string.IsNullOrEmpty(text) || measureWidth(text) <= maxWidth) return text ?? string.Empty;

        for (int length = text.Length - 1; length > 0; length--)
        {
            string candidate = text[..length].TrimEnd() + Ellipsis;
            if (measureWidth(candidate) <= maxWidth) return candidate;
        }

        return Ellipsis;
    }

    /// <summary>
    /// How wide each course card should be so that as many columns as possible fit.
    /// Cards never become narrower than their minimum width.
    /// </summary>
    public static int GetCardWidth(int availableWidth, int minimumCardWidth, int cardMargin)
    {
        int slot = minimumCardWidth + cardMargin;
        int columns = Math.Max(1, availableWidth / Math.Max(1, slot));
        return Math.Max(minimumCardWidth, availableWidth / columns - cardMargin);
    }

    /// <summary>
    /// Draws the standard course marker: the course colour, the diagonal accent and a border
    /// that stays visible for very light or very dark course colours in both themes.
    /// </summary>
    public static void DrawMarker(Graphics graphics, Rectangle bounds, Color color)
    {
        if (bounds.Width <= 0 || bounds.Height <= 0) return;

        using SolidBrush fill = new SolidBrush(color);
        using Pen border = new Pen(GetMarkerBorder());
        graphics.FillRectangle(fill, bounds);
        CourseAccent.DrawStripes(graphics, bounds, stripeCount: 2);
        graphics.DrawRectangle(border, bounds);
    }

    private static Color GetMarkerBorder()
    {
        return ThemeManager.Current == ThemePalette.Dark
            ? Color.FromArgb(132, 136, 148)
            : Color.FromArgb(140, 140, 150);
    }
}
