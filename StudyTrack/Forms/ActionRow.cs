using System.ComponentModel;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
using StudyTrack.Helpers;

namespace StudyTrack.Forms;

/// <summary>
/// A full-width clickable row with an icon, a title, a short description and an arrow,
/// like the rows in Windows Settings. It is a Button, so Click and the keyboard work as usual.
/// </summary>
public class ActionRow : Button
{
    private string glyph = string.Empty;
    private string description = string.Empty;
    private Tone tone = Tone.Neutral;
    private bool hovering;

    public ActionRow()
    {
        SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
            ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
        Cursor = Cursors.Hand;
        Size = new Size(400, 56);
    }

    /// <summary>An icon character from Segoe MDL2 Assets, for example "" for download.</summary>
    [Category("Appearance"), DefaultValue("")]
    public string Glyph
    {
        get => glyph;
        set { glyph = value ?? string.Empty; Invalidate(); }
    }

    /// <summary>Smaller grey text under the title. Leave empty for a single line.</summary>
    [Category("Appearance"), DefaultValue("")]
    public string Description
    {
        get => description;
        set { description = value ?? string.Empty; Invalidate(); }
    }

    /// <summary>Danger shows the row in red, for actions that replace or remove data.</summary>
    [Category("Appearance"), DefaultValue(Tone.Neutral)]
    public Tone Tone
    {
        get => tone;
        set { tone = value; Invalidate(); }
    }

    protected override void OnMouseEnter(EventArgs e)
    {
        base.OnMouseEnter(e);
        hovering = true;
        Invalidate();
    }

    protected override void OnMouseLeave(EventArgs e)
    {
        base.OnMouseLeave(e);
        hovering = false;
        Invalidate();
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        ThemePalette palette = ThemeManager.Current;
        Graphics graphics = e.Graphics;
        graphics.Clear(BackColor);
        graphics.SmoothingMode = SmoothingMode.AntiAlias;
        graphics.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;

        // A soft highlight shows the row can be clicked.
        if (hovering && Enabled)
        {
            using GraphicsPath back = CardPanel.CreateRoundedRectangle(new RectangleF(0, 0, Width - 1, Height - 1), LogicalToDeviceUnits(6));
            using SolidBrush hover = new SolidBrush(palette.GetToneBackground(tone == Tone.Danger ? Tone.Danger : Tone.Accent, BackColor));
            graphics.FillPath(hover, back);
        }

        Color iconColor = tone == Tone.Danger ? palette.GetToneColor(Tone.Danger) : palette.MutedText;
        Color titleColor = tone == Tone.Danger ? palette.GetToneColor(Tone.Danger) : palette.Text;
        if (!Enabled) iconColor = titleColor = palette.MutedText;

        int iconArea = LogicalToDeviceUnits(44);
        int arrowArea = LogicalToDeviceUnits(36);
        using Font iconFont = AppFonts.Create(IconBadge.IconFont, 12F);
        using Font arrowFont = AppFonts.Create(IconBadge.IconFont, 9F);
        using Font small = AppFonts.Create(AppFonts.Body, 9F);
        using SolidBrush iconBrush = new SolidBrush(iconColor);
        using SolidBrush titleBrush = new SolidBrush(titleColor);
        using SolidBrush muted = new SolidBrush(palette.MutedText);
        using StringFormat centered = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
        using StringFormat oneLine = new StringFormat
        {
            LineAlignment = StringAlignment.Center,
            Trimming = StringTrimming.EllipsisCharacter,
            FormatFlags = StringFormatFlags.NoWrap
        };

        graphics.DrawString(glyph, iconFont, iconBrush, new RectangleF(0, 0, iconArea, Height), centered);
        graphics.DrawString("", arrowFont, muted, new RectangleF(Width - arrowArea, 0, arrowArea, Height), centered);

        float textWidth = Math.Max(1, Width - iconArea - arrowArea);
        float titleHeight = Font.GetHeight(graphics);
        float detailHeight = description.Length > 0 ? small.GetHeight(graphics) : 0;
        float top = (Height - titleHeight - detailHeight) / 2F;
        graphics.DrawString(Text, Font, titleBrush, new RectangleF(iconArea, top, textWidth, titleHeight), oneLine);
        if (description.Length > 0)
            graphics.DrawString(description, small, muted, new RectangleF(iconArea, top + titleHeight, textWidth, detailHeight), oneLine);

        if (Focused && ShowFocusCues)
        {
            Rectangle focus = new Rectangle(1, 1, Width - 3, Height - 3);
            ControlPaint.DrawFocusRectangle(graphics, focus, palette.Text, BackColor);
        }
    }
}
