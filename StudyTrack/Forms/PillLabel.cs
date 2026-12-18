using System.ComponentModel;
using System.Diagnostics;
using System.Drawing.Text;
using StudyTrack.Helpers;

namespace StudyTrack.Forms;

/// <summary>
/// Short text in a rounded badge tinted with a colour, plus a small dot in that colour.
/// Used for course codes, so any course colour stays readable: the text itself keeps
/// the normal text colour and only the background and dot use the course colour.
/// </summary>
public class PillLabel : Control
{
    private static readonly Color DefaultPillColor = Color.FromArgb(15, 118, 110);
    private Color pillColor = DefaultPillColor;

    public PillLabel()
    {
        SetStyle(ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw |
            ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint, true);
        Font = AppFonts.Create(AppFonts.Heading, 9F);
        Size = new Size(90, 26);
    }

    [Category("Appearance")]
    public Color PillColor
    {
        get => pillColor;
        set { pillColor = value; Invalidate(); }
    }

    // Lets the Designer know when PillColor differs from the default.
    private bool ShouldSerializePillColor() => pillColor != DefaultPillColor;
    private void ResetPillColor() => PillColor = DefaultPillColor;

    /// <summary>The width the pill needs to show all of its text.</summary>
    public int GetPreferredWidth()
    {
        using Graphics graphics = CreateGraphics();
        float dotArea = LogicalToDeviceUnits(16);
        float sides = LogicalToDeviceUnits(10);
        return (int)Math.Ceiling(graphics.MeasureString(Text, Font).Width + dotArea + sides * 2);
    }

    protected override void OnTextChanged(EventArgs e)
    {
        base.OnTextChanged(e);
        Invalidate();
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        Graphics graphics = e.Graphics;
        graphics.Clear(BackColor);
        if (Width < 8 || Height < 8 || string.IsNullOrEmpty(Text)) return;

        try
        {
            ThemePalette palette = ThemeManager.Current;
            graphics.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;
            RectangleF bounds = new RectangleF(0, 0, Width - 1, Height - 1);
            Pill.Draw(graphics, bounds, string.Empty, Font, palette.GetTint(pillColor, BackColor), palette.Text);

            // A dot in the exact colour on the left, then the text beside it.
            float dot = LogicalToDeviceUnits(8);
            float left = LogicalToDeviceUnits(10);
            graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            using (SolidBrush dotBrush = new SolidBrush(pillColor))
                graphics.FillEllipse(dotBrush, left, (Height - dot) / 2F, dot, dot);

            float textLeft = left + dot + LogicalToDeviceUnits(6);
            RectangleF textArea = new RectangleF(textLeft, 0, Math.Max(1, Width - textLeft - LogicalToDeviceUnits(8)), Height);
            using SolidBrush text = new SolidBrush(palette.Text);
            using StringFormat format = new StringFormat
            {
                LineAlignment = StringAlignment.Center,
                Trimming = StringTrimming.EllipsisCharacter,
                FormatFlags = StringFormatFlags.NoWrap
            };
            graphics.DrawString(Text, Font, text, textArea, format);
        }
        catch (Exception exception)
        {
            Debug.WriteLine(exception);
        }
    }
}
