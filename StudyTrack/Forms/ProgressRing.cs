using System.ComponentModel;
using System.Diagnostics;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
using StudyTrack.Helpers;

namespace StudyTrack.Forms;

/// <summary>
/// A round progress gauge with large text in the middle, such as "16:42" or "80.5%",
/// and a short caption under it. The page sets the values; the ring only draws them.
/// </summary>
public class ProgressRing : Control
{
    private int value;
    private string centerText = string.Empty;
    private string caption = string.Empty;
    private Tone tone = Tone.Accent;
    private int thickness = 10;
    private int maxDiameter;

    public ProgressRing()
    {
        SetStyle(ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw |
            ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint, true);
        Size = new Size(160, 160);
    }

    /// <summary>How full the ring is, from 0 to 100.</summary>
    [Category("Appearance"), DefaultValue(0)]
    public int Value
    {
        get => value;
        set { this.value = Math.Clamp(value, 0, 100); Invalidate(); }
    }

    [Category("Appearance"), DefaultValue("")]
    public string CenterText
    {
        get => centerText;
        set { centerText = value ?? string.Empty; Invalidate(); }
    }

    [Category("Appearance"), DefaultValue("")]
    public string Caption
    {
        get => caption;
        set { caption = value ?? string.Empty; Invalidate(); }
    }

    /// <summary>The colour of the filled part: Accent normally, Success for a break.</summary>
    [Category("Appearance"), DefaultValue(Tone.Accent)]
    public Tone Tone
    {
        get => tone;
        set { tone = value; Invalidate(); }
    }

    /// <summary>Width of the ring in logical pixels (before display scaling).</summary>
    [Category("Appearance"), DefaultValue(10)]
    public int Thickness
    {
        get => thickness;
        set { thickness = Math.Max(2, value); Invalidate(); }
    }

    /// <summary>The largest the ring may grow, in logical pixels. 0 means no limit.</summary>
    [Category("Layout"), DefaultValue(0)]
    public int MaxDiameter
    {
        get => maxDiameter;
        set { maxDiameter = Math.Max(0, value); Invalidate(); }
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        Graphics graphics = e.Graphics;
        graphics.Clear(BackColor);
        int size = Math.Min(Width, Height);
        if (maxDiameter > 0) size = Math.Min(size, LogicalToDeviceUnits(maxDiameter));
        if (size < 24) return;

        ThemePalette palette = ThemeManager.Current;
        try
        {
            graphics.SmoothingMode = SmoothingMode.AntiAlias;
            graphics.TextRenderingHint = TextRenderingHint.AntiAliasGridFit;

            // Keep the ring round and centred, with room for half the pen on each side.
            float pen = Math.Min(LogicalToDeviceUnits(thickness), size / 6F);
            float diameter = size - pen - 2;
            RectangleF ring = new RectangleF((Width - diameter) / 2F, (Height - diameter) / 2F, diameter, diameter);

            using (Pen track = new Pen(palette.DrawingLine, pen))
                graphics.DrawEllipse(track, ring);

            if (value > 0)
            {
                using Pen fill = new Pen(palette.GetToneColor(tone), pen)
                {
                    StartCap = LineCap.Round,
                    EndCap = LineCap.Round
                };
                if (value >= 100) graphics.DrawEllipse(fill, ring);
                else graphics.DrawArc(fill, ring, -90, value * 3.6F);
            }

            // The big text grows with the ring; the caption keeps a normal reading size.
            using Font big = AppFonts.Create(AppFonts.Heading, Math.Max(8F, diameter * 0.2F), FontStyle.Regular, GraphicsUnit.Pixel);
            using Font small = AppFonts.Create(AppFonts.Body, diameter < LogicalToDeviceUnits(150) ? 9F : 10F);
            using SolidBrush text = new SolidBrush(palette.Text);
            using SolidBrush muted = new SolidBrush(palette.MutedText);
            using StringFormat centered = new StringFormat
            {
                Alignment = StringAlignment.Center,
                LineAlignment = StringAlignment.Center,
                Trimming = StringTrimming.EllipsisCharacter,
                FormatFlags = StringFormatFlags.NoWrap
            };

            float bigHeight = big.GetHeight(graphics);
            float smallHeight = caption.Length > 0 ? small.GetHeight(graphics) : 0;
            float top = ring.Top + (diameter - bigHeight - smallHeight) / 2F;
            float inner = diameter - pen * 2;
            float left = ring.Left + pen;
            graphics.DrawString(centerText, big, text, new RectangleF(left, top, inner, bigHeight), centered);
            if (caption.Length > 0)
                graphics.DrawString(caption, small, muted, new RectangleF(left, top + bigHeight, inner, smallHeight), centered);
        }
        catch (Exception exception)
        {
            Debug.WriteLine(exception);
        }
    }
}
