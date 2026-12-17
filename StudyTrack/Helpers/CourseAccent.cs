using System.Drawing.Drawing2D;

namespace StudyTrack.Helpers;

/// <summary>
/// Draws the diagonal course accents shared by the cards and Dashboard.
/// </summary>
internal static class CourseAccent
{
    internal static Color BadgeBack { get; } = Color.FromArgb(32, 36, 45);

    internal static void DrawStripes(Graphics graphics, RectangleF bounds, int stripeCount)
    {
        if (bounds.Width <= 0 || bounds.Height <= 0) return;

        GraphicsState original = graphics.Save();
        try
        {
            // Keep the diagonals inside the accent without disturbing the caller's clip.
            graphics.SetClip(bounds, CombineMode.Intersect);
            using var stripe = new SolidBrush(Color.FromArgb(50, Color.White));
            float step = bounds.Height;
            for (int index = stripeCount; index > 0; index--)
            {
                float x = bounds.Right - index * step;
                graphics.FillPolygon(stripe, new PointF[]
                {
                    new(x, bounds.Bottom), new(x + step / 2, bounds.Bottom),
                    new(x + step * 1.5F, bounds.Top), new(x + step, bounds.Top)
                });
            }
        }
        finally
        {
            graphics.Restore(original);
        }
    }
}
