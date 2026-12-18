using System.Diagnostics;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
using StudyTrack.Helpers;

namespace StudyTrack.Forms;

/// <summary>
/// Draws a small completed/pending ring with a short summary beside it, such as
/// "1 of 6 done". The counts are passed in by the dashboard.
/// </summary>
public class CompletionDonutChart : Control
{
    private int completed;
    private int pending;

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
        if (Width < 32 || Height < 24) return;

        ThemePalette palette = ThemeManager.Current;
        using SolidBrush muted = new SolidBrush(palette.MutedText);
        try
        {
            Graphics graphics = e.Graphics;
            graphics.SmoothingMode = SmoothingMode.AntiAlias;
            graphics.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;
            using Font main = AppFonts.Create(AppFonts.Heading, 12F);
            using Font detail = AppFonts.Create(AppFonts.Body, 9F);
            using SolidBrush text = new SolidBrush(palette.Text);

            // The ring sits on the left, as tall as the control allows.
            float diameter = Math.Min(Height - 2, LogicalToDeviceUnits(64));
            float thickness = Math.Max(4, diameter * 0.17F);
            RectangleF ring = new RectangleF(thickness / 2 + 1, (Height - diameter) / 2 + thickness / 2,
                diameter - thickness, diameter - thickness);
            double total = (double)completed + pending;

            // Pending work is the grey track; finished work is drawn over it in the accent colour.
            using (Pen trackPen = new Pen(palette.DrawingLine, thickness))
                graphics.DrawEllipse(trackPen, ring);

            float completedAngle = total == 0 ? 0 : (float)(completed / total * 360);
            if (completedAngle >= 360)
            {
                using Pen full = new Pen(palette.AccentOnPanel, thickness);
                graphics.DrawEllipse(full, ring);
            }
            else if (completedAngle > 0)
            {
                using Pen done = new Pen(palette.AccentOnPanel, thickness);
                graphics.DrawArc(done, ring, -90, completedAngle);
            }

            var (mainText, detailText) = DashboardDisplay.FormatCompletion(completed, pending);
            float textLeft = diameter + LogicalToDeviceUnits(14);
            float mainHeight = main.GetHeight(graphics);
            float detailHeight = detail.GetHeight(graphics);
            float top = (Height - mainHeight - detailHeight) / 2;
            using StringFormat oneLine = new StringFormat
            {
                Trimming = StringTrimming.EllipsisCharacter,
                FormatFlags = StringFormatFlags.NoWrap
            };
            float width = Math.Max(1, Width - textLeft);
            graphics.DrawString(mainText, main, text, new RectangleF(textLeft, top, width, mainHeight), oneLine);
            graphics.DrawString(detailText, detail, muted, new RectangleF(textLeft, top + mainHeight, width, detailHeight), oneLine);
        }
        catch (Exception exception)
        {
            Debug.WriteLine(exception);
            e.Graphics.DrawString("Chart unavailable. Please reopen Dashboard.", Font, muted, ClientRectangle);
        }
    }
}
