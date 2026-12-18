using System.Drawing.Drawing2D;
using StudyTrack.Helpers;

namespace StudyTrack.Forms;

/// <summary>
/// Draws a small rounded badge ("pill") with text, such as "Overdue" or "45 min".
/// Shared by the lists and grids that show coloured badges.
/// </summary>
public static class Pill
{
    /// <summary>The width a pill needs for its text, including the space on both sides.</summary>
    public static float MeasureWidth(Graphics graphics, string text, Font font, float sidePadding)
    {
        return graphics.MeasureString(text, font).Width + sidePadding * 2;
    }

    /// <summary>
    /// Draws a pill coloured by tone: a soft tinted background with darker text.
    /// Neutral pills use the normal text colour so they stay readable.
    /// </summary>
    public static void Draw(Graphics graphics, RectangleF bounds, string text, Font font, Tone tone, Color panelBack)
    {
        ThemePalette palette = ThemeManager.Current;
        Color back = palette.GetToneBackground(tone, panelBack);
        Color fore = tone == Tone.Neutral ? palette.Text : palette.GetToneColor(tone);
        Draw(graphics, bounds, text, font, back, fore);
    }

    /// <summary>Draws a pill with any background and text colour.</summary>
    public static void Draw(Graphics graphics, RectangleF bounds, string text, Font font, Color back, Color fore)
    {
        if (bounds.Width <= 0 || bounds.Height <= 0) return;

        SmoothingMode oldSmoothing = graphics.SmoothingMode;
        graphics.SmoothingMode = SmoothingMode.AntiAlias;
        using (GraphicsPath shape = CardPanel.CreateRoundedRectangle(bounds, bounds.Height / 2F))
        using (SolidBrush fill = new SolidBrush(back))
        {
            graphics.FillPath(fill, shape);
        }

        using SolidBrush textBrush = new SolidBrush(fore);
        using StringFormat centered = new StringFormat
        {
            Alignment = StringAlignment.Center,
            LineAlignment = StringAlignment.Center,
            Trimming = StringTrimming.EllipsisCharacter,
            FormatFlags = StringFormatFlags.NoWrap
        };
        graphics.DrawString(text, font, textBrush, bounds, centered);
        graphics.SmoothingMode = oldSmoothing;
    }
}
