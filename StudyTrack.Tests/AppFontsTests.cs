using System.Drawing;
using System.Windows.Forms;
using StudyTrack.Helpers;

namespace StudyTrack.Tests;

public class AppFontsTests
{
    // A name no PC has installed, so Windows substitutes another font for it.
    private const string MissingFont = "StudyTrack Missing Font 12345";

    [Fact]
    public void InstalledFont_IsKept()
    {
        using Font font = new Font(AppFonts.Fallback, 10F);

        Assert.Null(AppFonts.GetReplacement(font));
    }

    [Fact]
    public void MissingFont_BecomesSegoeUiWithTheSameSizeAndStyle()
    {
        using Font missing = new Font(MissingFont, 11F, FontStyle.Italic);

        using Font? replacement = AppFonts.GetReplacement(missing);

        Assert.NotNull(replacement);
        Assert.Equal(AppFonts.Fallback, replacement.Name);
        Assert.Equal(11F, replacement.Size);
        Assert.Equal(FontStyle.Italic, replacement.Style);
    }

    [Fact]
    public void MissingHeadingFont_StaysBoldInTheFallback()
    {
        using Font missing = new Font("Bahnschrift " + MissingFont, 24F);

        using Font? replacement = AppFonts.GetReplacement(missing);

        Assert.NotNull(replacement);
        Assert.True(replacement.Bold);
    }

    [Fact]
    public void Create_ReturnsTheFallbackWhenTheFontIsMissing()
    {
        using Font font = AppFonts.Create(MissingFont, 9F, FontStyle.Bold);

        Assert.Equal(AppFonts.Fallback, font.Name);
        Assert.True(font.Bold);
    }

    [Fact]
    public void ReplaceMissingFonts_FixesControlsAndGridCellStyles()
    {
        using Panel panel = new Panel { Font = new Font(MissingFont, 10F) };
        using Label inherited = new Label();
        using DataGridView grid = new DataGridView();
        grid.ColumnHeadersDefaultCellStyle.Font = new Font(MissingFont, 10F, FontStyle.Bold);
        panel.Controls.Add(inherited);
        panel.Controls.Add(grid);

        AppFonts.ReplaceMissingFonts(panel);

        Assert.Equal(AppFonts.Fallback, panel.Font.Name);
        Assert.Equal(AppFonts.Fallback, inherited.Font.Name);
        Assert.Equal(AppFonts.Fallback, grid.ColumnHeadersDefaultCellStyle.Font!.Name);
    }
}
