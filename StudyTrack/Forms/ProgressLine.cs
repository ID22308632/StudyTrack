using System.ComponentModel;
using System.Drawing.Drawing2D;
using StudyTrack.Helpers;

namespace StudyTrack.Forms;

/// <summary>
/// A thin rounded progress bar, used for subtask progress on the Dashboard.
/// </summary>
public class ProgressLine : Control
{
    private double value;
    private Color barColor = Color.Empty;

    public ProgressLine()
    {
        SetStyle(ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw |
            ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint, true);
        Size = new Size(200, 8);
    }

    /// <summary>Progress from 0 to 100.</summary>
    [Category("Behavior"), DefaultValue(0d)]
    public double Value
    {
        get => value;
        set { this.value = double.IsFinite(value) ? Math.Clamp(value, 0, 100) : 0; Invalidate(); }
    }

    /// <summary>
    /// The colour of the filled part. Leave it empty to use the theme's accent colour.
    /// </summary>
    [Category("Appearance")]
    public Color BarColor
    {
        get => barColor;
        set { barColor = value; Invalidate(); }
    }

    // Lets the Designer know when BarColor has been set.
    private bool ShouldSerializeBarColor() => !barColor.IsEmpty;
    private void ResetBarColor() => BarColor = Color.Empty;

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        ThemePalette palette = ThemeManager.Current;
        Graphics graphics = e.Graphics;
        graphics.Clear(BackColor);
        graphics.SmoothingMode = SmoothingMode.AntiAlias;

        int height = Math.Min(Height, LogicalToDeviceUnits(6));
        RectangleF track = new RectangleF(0, (Height - height) / 2F, Width - 1, height);
        if (track.Width <= 0) return;

        using (GraphicsPath trackPath = CardPanel.CreateRoundedRectangle(track, height / 2F))
        using (SolidBrush trackBrush = new SolidBrush(palette.DrawingLine))
        {
            graphics.FillPath(trackBrush, trackPath);
        }

        if (value <= 0) return;
        RectangleF filled = track with { Width = Math.Max(height, (float)(track.Width * value / 100)) };
        using GraphicsPath fillPath = CardPanel.CreateRoundedRectangle(filled, height / 2F);
        using SolidBrush fillBrush = new SolidBrush(barColor.IsEmpty ? palette.AccentOnPanel : barColor);
        graphics.FillPath(fillBrush, fillPath);
    }
}
