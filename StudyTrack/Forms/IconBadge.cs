using System.ComponentModel;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
using StudyTrack.Helpers;

namespace StudyTrack.Forms;

/// <summary>
/// A small coloured circle with an icon from the Segoe MDL2 Assets font,
/// which is part of Windows 10 and 11, so no image files are needed.
/// </summary>
public class IconBadge : Control
{
    public const string IconFont = "Segoe MDL2 Assets";
    private string glyph = "\uE9D5";
    private Tone tone = Tone.Accent;
    private bool showCircle = true;

    public IconBadge()
    {
        SetStyle(ControlStyles.SupportsTransparentBackColor | ControlStyles.OptimizedDoubleBuffer |
            ControlStyles.ResizeRedraw | ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint, true);
        Size = new Size(36, 36);
    }

    /// <summary>The icon character, for example "\uE787" for a calendar.</summary>
    [Category("Appearance"), DefaultValue("\uE9D5")]
    public string Glyph
    {
        get => glyph;
        set { glyph = value ?? string.Empty; Invalidate(); }
    }

    [Category("Appearance"), DefaultValue(Tone.Accent)]
    public Tone Tone
    {
        get => tone;
        set { tone = value; Invalidate(); }
    }

    /// <summary>False draws the icon alone, without the soft circle behind it.</summary>
    [Category("Appearance"), DefaultValue(true)]
    public bool ShowCircle
    {
        get => showCircle;
        set { showCircle = value; Invalidate(); }
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        int size = Math.Min(Width, Height);
        if (size < 8) return;

        ThemePalette palette = ThemeManager.Current;
        Graphics graphics = e.Graphics;
        graphics.SmoothingMode = SmoothingMode.AntiAlias;
        graphics.TextRenderingHint = TextRenderingHint.AntiAliasGridFit;
        RectangleF circle = new RectangleF((Width - size) / 2F, (Height - size) / 2F, size - 1, size - 1);

        if (showCircle)
        {
            using SolidBrush back = new SolidBrush(palette.GetToneBackground(tone, BackColor));
            graphics.FillEllipse(back, circle);
        }

        float iconSize = showCircle ? size * 0.44F : size * 0.7F;
        using Font font = AppFonts.Create(IconFont, iconSize, FontStyle.Regular, GraphicsUnit.Pixel);
        using SolidBrush fore = new SolidBrush(palette.GetToneColor(tone));
        using StringFormat centered = new StringFormat
        {
            Alignment = StringAlignment.Center,
            LineAlignment = StringAlignment.Center
        };
        graphics.DrawString(glyph, font, fore, circle, centered);
    }
}
