using System.Diagnostics;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
using StudyTrack.Helpers;
using StudyTrack.Models;

namespace StudyTrack.Forms;

/// <summary>
/// Draws one horizontal bar per course, labelled with the course name and its number
/// of tasks. Data is supplied by the dashboard; the chart never loads its own data.
/// </summary>
public class TasksPerCourseChart : Control
{
    private List<(string Name, int Count, Color Color)> bars = new();

    public TasksPerCourseChart()
    {
        DoubleBuffered = true;
        ResizeRedraw = true;
        Font = AppFonts.Create(AppFonts.Body, 9F);
        ThemeManager.Apply(this);
    }

    public void SetData(IReadOnlyList<Course> courses, IReadOnlyDictionary<int, int> counts)
    {
        List<(string Name, int Count, Color Color)> updated = new();
        foreach (Course course in courses)
        {
            counts.TryGetValue(course.Id, out int count);
            // A course without a name falls back to its code, so no bar is unlabelled.
            string name = string.IsNullOrWhiteSpace(course.Name) ? CourseDisplay.GetShortLabel(course) : course.Name.Trim();
            updated.Add((name, Math.Max(0, count), CourseDisplay.ParseColor(course.ColorHex)));
        }

        bars = updated;
        Invalidate();
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        if (Width < 32 || Height < 16) return;

        ThemePalette palette = ThemeManager.Current;
        using SolidBrush muted = new SolidBrush(palette.MutedText);
        try
        {
            Graphics graphics = e.Graphics;
            graphics.SmoothingMode = SmoothingMode.AntiAlias;
            graphics.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;
            using Font labels = AppFonts.Create(AppFonts.Body, 10F);
            using SolidBrush text = new SolidBrush(palette.Text);
            using SolidBrush track = new SolidBrush(palette.DrawingLine);
            using StringFormat left = new StringFormat
            {
                LineAlignment = StringAlignment.Center,
                Trimming = StringTrimming.EllipsisCharacter,
                FormatFlags = StringFormatFlags.NoWrap
            };
            using StringFormat right = new StringFormat(left) { Alignment = StringAlignment.Far };

            if (bars.Count == 0)
            {
                using StringFormat centered = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
                graphics.DrawString("No courses yet", labels, muted, ClientRectangle, centered);
                return;
            }

            float labelHeight = labels.GetHeight(graphics);
            int barHeight = LogicalToDeviceUnits(8);
            int rowGap = LogicalToDeviceUnits(10);
            float rowHeight = labelHeight + LogicalToDeviceUnits(3) + barHeight + rowGap;
            int countWidth = LogicalToDeviceUnits(36);

            // Show as many whole rows as fit; the last line says how many are hidden.
            int fitting = Math.Max(1, (int)((Height + rowGap) / rowHeight));
            int shown = bars.Count <= fitting ? bars.Count : Math.Max(1, fitting - 1);
            int maximum = Math.Max(1, bars.Max(bar => bar.Count));

            for (int index = 0; index < shown; index++)
            {
                var bar = bars[index];
                float top = index * rowHeight;
                graphics.DrawString(bar.Name, labels, text,
                    new RectangleF(0, top, Width - countWidth, labelHeight), left);
                graphics.DrawString(bar.Count.ToString(), labels, muted,
                    new RectangleF(Width - countWidth, top, countWidth - 1, labelHeight), right);

                RectangleF full = new RectangleF(0, top + labelHeight + LogicalToDeviceUnits(3), Width - 1, barHeight);
                using (GraphicsPath trackPath = CardPanel.CreateRoundedRectangle(full, barHeight / 2F))
                    graphics.FillPath(track, trackPath);

                if (bar.Count > 0)
                {
                    RectangleF filled = full with { Width = Math.Max(barHeight, full.Width * bar.Count / maximum) };
                    using GraphicsPath fillPath = CardPanel.CreateRoundedRectangle(filled, barHeight / 2F);
                    using SolidBrush fill = new SolidBrush(bar.Color);
                    graphics.FillPath(fill, fillPath);
                }
            }

            if (shown < bars.Count)
            {
                graphics.DrawString($"+{bars.Count - shown} more courses", labels, muted,
                    new RectangleF(0, shown * rowHeight, Width, labelHeight), left);
            }
        }
        catch (Exception exception)
        {
            Debug.WriteLine(exception);
            e.Graphics.DrawString("Chart unavailable. Please reopen Dashboard.", Font, muted, ClientRectangle);
        }
    }
}
