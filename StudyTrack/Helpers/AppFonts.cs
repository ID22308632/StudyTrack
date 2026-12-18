namespace StudyTrack.Helpers;

/// <summary>
/// The two fonts StudyTrack uses, plus a safety net for PCs that do not have them.
/// Headings use Bahnschrift; body text uses Segoe UI Variable Text (Windows 11).
/// </summary>
public static class AppFonts
{
    public const string Body = "Segoe UI Variable Text";
    public const string Heading = "Bahnschrift SemiBold";

    // Installed on every Windows version StudyTrack supports.
    public const string Fallback = "Segoe UI";

    /// <summary>
    /// Creates a font, using Segoe UI when the requested font is not installed.
    /// Use this for fonts created in code, such as in OnPaint.
    /// </summary>
    public static Font Create(string family, float size, FontStyle style = FontStyle.Regular,
        GraphicsUnit unit = GraphicsUnit.Point)
    {
        Font font = new Font(family, size, style, unit);
        Font? replacement = GetReplacement(font);
        if (replacement == null) return font;

        font.Dispose();
        return replacement;
    }

    /// <summary>
    /// Windows quietly swaps a missing font for the old Microsoft Sans Serif. When that
    /// happened, returns the same size in Segoe UI instead; otherwise returns null.
    /// </summary>
    public static Font? GetReplacement(Font? font)
    {
        if (font == null || string.IsNullOrEmpty(font.OriginalFontName)) return null;
        if (string.Equals(font.Name, font.OriginalFontName, StringComparison.OrdinalIgnoreCase)) return null;

        // The heading font is a semibold family, so keep headings bold in the fallback.
        FontStyle style = font.OriginalFontName.StartsWith("Bahnschrift", StringComparison.OrdinalIgnoreCase)
            ? font.Style | FontStyle.Bold
            : font.Style;
        return new Font(Fallback, font.Size, style, font.Unit);
    }

    /// <summary>
    /// Replaces missing fonts on one control (and, for grids, on their cell styles).
    /// </summary>
    public static void ReplaceMissingFont(Control control)
    {
        Font? replacement = GetReplacement(control.Font);
        if (replacement != null) control.Font = replacement;

        if (control is DataGridView grid)
        {
            ReplaceMissingFont(grid.ColumnHeadersDefaultCellStyle);
            ReplaceMissingFont(grid.DefaultCellStyle);
            ReplaceMissingFont(grid.RowsDefaultCellStyle);
            ReplaceMissingFont(grid.AlternatingRowsDefaultCellStyle);
        }
    }

    /// <summary>
    /// Replaces missing fonts on a control and everything inside it.
    /// </summary>
    public static void ReplaceMissingFonts(Control root)
    {
        foreach (Control child in root.Controls) ReplaceMissingFonts(child);
        ReplaceMissingFont(root);
    }

    private static void ReplaceMissingFont(DataGridViewCellStyle style)
    {
        Font? replacement = GetReplacement(style.Font);
        if (replacement != null) style.Font = replacement;
    }
}
