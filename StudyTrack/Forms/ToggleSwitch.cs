using System.Drawing.Drawing2D;
using StudyTrack.Helpers;

namespace StudyTrack.Forms;

/// <summary>
/// An on/off switch. It is a normal CheckBox underneath, so Checked, CheckedChanged,
/// the Space key and screen readers all work as usual; only the drawing is different.
/// </summary>
public class ToggleSwitch : CheckBox
{
    public ToggleSwitch()
    {
        SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
            ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
        AutoSize = false;
        Size = new Size(46, 26);
        Cursor = Cursors.Hand;
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        ThemePalette palette = ThemeManager.Current;
        Graphics graphics = e.Graphics;
        graphics.Clear(BackColor);
        graphics.SmoothingMode = SmoothingMode.AntiAlias;

        // The track is a pill; the white knob sits on the right when the switch is on.
        int trackHeight = Math.Min(Height - 4, LogicalToDeviceUnits(22));
        int trackWidth = Math.Min(Width - 4, trackHeight * 2);
        RectangleF track = new RectangleF(2, (Height - trackHeight) / 2F, trackWidth, trackHeight);
        Color trackColor = !Enabled ? palette.DrawingLine
            : Checked ? palette.Accent
            : ThemeManager.Current == ThemePalette.Dark ? Color.FromArgb(96, 100, 112) : Color.FromArgb(190, 192, 200);

        using (GraphicsPath pill = CardPanel.CreateRoundedRectangle(track, trackHeight / 2F))
        using (SolidBrush trackBrush = new SolidBrush(trackColor))
        {
            graphics.FillPath(trackBrush, pill);
        }

        float knobSize = trackHeight - LogicalToDeviceUnits(6);
        float knobLeft = Checked ? track.Right - knobSize - LogicalToDeviceUnits(3) : track.Left + LogicalToDeviceUnits(3);
        using (SolidBrush knob = new SolidBrush(Enabled ? Color.White : palette.PanelBack))
        {
            graphics.FillEllipse(knob, knobLeft, track.Top + (trackHeight - knobSize) / 2F, knobSize, knobSize);
        }

        // Show where the keyboard focus is, as Windows does for a normal check box.
        if (Focused && ShowFocusCues)
        {
            RectangleF ring = RectangleF.Inflate(track, 1.5F, 1.5F);
            using GraphicsPath focusPath = CardPanel.CreateRoundedRectangle(ring, ring.Height / 2F);
            using Pen focus = new Pen(palette.AccentOnPanel, 1.5F) { DashStyle = DashStyle.Dot };
            graphics.DrawPath(focus, focusPath);
        }
    }

    // Redraw straight away when the value or the enabled state changes.
    protected override void OnCheckedChanged(EventArgs e)
    {
        base.OnCheckedChanged(e);
        Invalidate();
    }

    protected override void OnEnabledChanged(EventArgs e)
    {
        base.OnEnabledChanged(e);
        Invalidate();
    }
}
