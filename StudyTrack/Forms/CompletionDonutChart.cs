using System.Diagnostics;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
using StudyTrack.Helpers;

namespace StudyTrack.Forms;

/// <summary>
/// Draws completed and pending counts passed in by the dashboard.
/// </summary>
public class CompletionDonutChart : Control
{
    private int completed;
    private int pending;
    private static readonly Color CompletedColor = Color.FromArgb(46, 125, 50);
    private static readonly Color PendingColor = Color.FromArgb(139, 30, 63);

    public CompletionDonutChart()
    {
        DoubleBuffered = true;
        ResizeRedraw = true;
        Font = AppFonts.Create(AppFonts.Body, 9F);
        ThemeManager.Apply(this);
    }

    public void SetData(int completedCount, int pendingCount)
    {
        completed = Math.Max(0, completedCount);
        pending = Math.Max(0, pendingCount);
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
            using Font heading = AppFonts.Create(AppFonts.Heading, 12F);
            using Font labels = AppFonts.Create(AppFonts.Body, 9F);
            using SolidBrush accent = new SolidBrush(palette.AccentOnPanel);
            using SolidBrush value = new SolidBrush(ForeColor);
            using SolidBrush green = new SolidBrush(CompletedColor);
            using SolidBrush maroon = new SolidBrush(PendingColor);
            using SolidBrush holeBrush = new SolidBrush(BackColor);
            using StringFormat centered = new StringFormat
            {
                Alignment = StringAlignment.Center,
                LineAlignment = StringAlignment.Center
            };
            graphics.DrawString("Completed vs pending", heading, accent,
                new RectangleF(14, 10, Width - 28, 28));
            double total = (double)completed + pending;
            if (total == 0)
            {
                graphics.DrawString("No data yet", labels, muted, ClientRectangle, centered);
                return;
            }

            float diameter = Math.Min(Width - 32, Height - 84);
            if (diameter <= 0) return;
            RectangleF ring = new RectangleF((Width - diameter) / 2,
                44 + (Height - 80 - diameter) / 2, diameter, diameter);
            float completedAngle = (float)(completed / total * 360);
            // Paint the full pending circle first; this also handles 0% and 100% cleanly.
            graphics.FillEllipse(maroon, ring);
            if (completedAngle >= 360)
                graphics.FillEllipse(green, ring);
            else if (completedAngle > 0)
                graphics.FillPie(green, ring.X, ring.Y, ring.Width, ring.Height, -90, completedAngle);

            RectangleF hole = RectangleF.Inflate(ring, -diameter * 0.18F, -diameter * 0.18F);
            graphics.FillEllipse(holeBrush, hole);
            using Font percentage = AppFonts.Create(AppFonts.Heading, Math.Clamp(diameter / 8, 8, 20), FontStyle.Regular, GraphicsUnit.Pixel);
            graphics.DrawString($"{completed / total * 100:0.#}%", percentage, value, hole, centered);

            int legendY = Height - 24;
            graphics.FillRectangle(green, 14, legendY + 3, 10, 10);
            graphics.DrawString("Completed", labels, muted, 30, legendY);
            float pendingX = Width / 2F + 6;
            graphics.FillRectangle(maroon, pendingX, legendY + 3, 10, 10);
            graphics.DrawString("Pending", labels, muted, pendingX + 16, legendY);
        }
        catch (Exception exception)
        {
            Debug.WriteLine(exception);
            e.Graphics.DrawString("Chart unavailable. Please reopen Dashboard.", Font, muted, ClientRectangle);
        }
    }
}
