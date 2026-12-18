using System.ComponentModel;
using StudyTrack.Helpers;

namespace StudyTrack.Forms;

/// <summary>
/// Draws the standard course colour marker on its own, for example beside a course name.
/// </summary>
public class CourseDot : Control
{
    private Color markerColor = Color.Gray;

    public CourseDot()
    {
        SetStyle(ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw |
            ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint, true);
        Size = new Size(16, 16);
    }

    [Category("Appearance")]
    public Color MarkerColor
    {
        get => markerColor;
        set { markerColor = value; Invalidate(); }
    }

    private bool ShouldSerializeMarkerColor() => markerColor != Color.Gray;
    private void ResetMarkerColor() => MarkerColor = Color.Gray;

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        e.Graphics.Clear(BackColor);
        int size = Math.Min(LogicalToDeviceUnits(CourseDisplay.MarkerSize), Math.Min(Width, Height) - 1);
        Rectangle marker = new Rectangle((Width - size) / 2, (Height - size) / 2, size, size);
        CourseDisplay.DrawMarker(e.Graphics, marker, markerColor);
    }
}
