using System.Diagnostics;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
using StudyTrack.Helpers;
using StudyTrack.Models;

namespace StudyTrack.Forms;

/// <summary>
/// Draws course counts supplied by the dashboard; never loads its own data.
/// </summary>
public class TasksPerCourseChart : Control
{
    private List<(string Code, int Count, Color Color)> bars = new();

    public TasksPerCourseChart()
    {
        DoubleBuffered = true;
        ResizeRedraw = true;
        Font = new Font("Segoe UI", 9F);
        ThemeManager.Apply(this);
    }

    public void SetData(IReadOnlyList<Course> courses, IReadOnlyDictionary<int, int> counts)
    {
        List<(string Code, int Count, Color Color)> updated = new();
        foreach (Course course in courses)
        {
            Color color = Color.Gray;
            try { color = ColorTranslator.FromHtml(course.ColorHex); }
            catch (Exception exception) { Debug.WriteLine(exception); }
            counts.TryGetValue(course.Id, out int count);
            updated.Add((course.Code, Math.Max(0, count), color));
        }

        bars = updated;
        Invalidate();
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        if (Width < 32 || Height < 32) return;

        ThemePalette palette = ThemeManager.Current;
        using SolidBrush muted = new SolidBrush(palette.DrawingMutedText);
        try
        {
            Graphics graphics = e.Graphics;
            graphics.SmoothingMode = SmoothingMode.AntiAlias;
            graphics.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;
            using Font heading = new Font("Segoe UI", 11F, FontStyle.Bold);
            using Font labels = new Font("Segoe UI", 9F);
            using SolidBrush accent = new SolidBrush(palette.AccentOnPanel);
            using SolidBrush values = new SolidBrush(ForeColor);
            using SolidBrush badgeBack = new SolidBrush(CourseAccent.BadgeBack);
            using StringFormat centered = new StringFormat
            {
                Alignment = StringAlignment.Center,
                LineAlignment = StringAlignment.Center,
                Trimming = StringTrimming.EllipsisCharacter,
                FormatFlags = StringFormatFlags.NoWrap
            };
            graphics.DrawString("Tasks per course", heading, accent,
                new RectangleF(14, 10, Width - 28, 28));

            if (bars.Count == 0)
            {
                graphics.DrawString("No data yet", labels, muted, ClientRectangle, centered);
                return;
            }

            RectangleF plot = new RectangleF(12, 58, Width - 24, Height - 96);
            if (plot.Height <= 0) return;
            using Pen grid = new Pen(palette.DrawingLine);
            for (int line = 0; line <= 2; line++)
            {
                float y = plot.Top + plot.Height * line / 2;
                graphics.DrawLine(grid, plot.Left, y, plot.Right, y);
            }

            // Scaling and positioning are drawing calculations, not assignment rules.
            int maximum = Math.Max(1, bars.Max(bar => bar.Count));
            float slotWidth = plot.Width / bars.Count;
            float barWidth = Math.Min(80, slotWidth * 0.6F);
            for (int index = 0; index < bars.Count; index++)
            {
                var bar = bars[index];
                float height = plot.Height * (bar.Count / (float)maximum);
                float x = plot.Left + index * slotWidth;
                float y = plot.Bottom - height;
                if (height > 0)
                {
                    float left = x + (slotWidth - barWidth) / 2;
                    using SolidBrush brush = new SolidBrush(bar.Color);
                    graphics.FillRectangle(brush, left, y, barWidth, height);
                    RectangleF barTop = new RectangleF(left, y, barWidth, Math.Min(18, height));
                    CourseAccent.DrawStripes(graphics, barTop, stripeCount: 3);
                }

                graphics.DrawString(bar.Count.ToString(), labels, values,
                    new RectangleF(x, y - 22, slotWidth, 20), centered);
                float badgeWidth = Math.Min(84, slotWidth - 4);
                if (badgeWidth > 0)
                {
                    RectangleF badge = new RectangleF(x + (slotWidth - badgeWidth) / 2,
                        plot.Bottom + 6, badgeWidth, 24);
                    graphics.FillRectangle(badgeBack, badge);
                    graphics.DrawString(bar.Code, labels, Brushes.White, badge, centered);
                }
            }
        }
        catch (Exception exception)
        {
            Debug.WriteLine(exception);
            e.Graphics.DrawString("Chart unavailable. Please reopen Dashboard.", Font, muted, ClientRectangle);
        }
    }
}
