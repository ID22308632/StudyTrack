using System.Diagnostics;
using System.Drawing.Drawing2D;
using System.Drawing.Text;

namespace StudyTrack.Forms;

/// <summary>
/// Paints a six-week month view using only the dates and colors supplied by its parent.
/// </summary>
public class CalendarGrid : Control
{
    private const int HeaderHeight = 32;
    private DateTime month = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
    private Dictionary<DateTime, List<Color>> dots = new();
    private static readonly Color Accent = Color.FromArgb(139, 30, 63);

    public DateTime SelectedDate { get; private set; } = DateTime.Today;
    public DateTime FirstVisibleDate => month.AddDays(-((int)month.DayOfWeek + 6) % 7);
    public event EventHandler? SelectedDateChanged;
    public event EventHandler? DateDoubleClicked;

    public CalendarGrid()
    {
        DoubleBuffered = true;
        ResizeRedraw = true;
        BackColor = Color.White;
        Font = new Font("Segoe UI", 9F);
    }

    public void SetData(DateTime displayedMonth, DateTime selectedDate,
        IReadOnlyDictionary<DateTime, List<Color>> deadlineColors)
    {
        month = new DateTime(displayedMonth.Year, displayedMonth.Month, 1);
        SelectedDate = selectedDate.Date;
        dots = deadlineColors.ToDictionary(pair => pair.Key.Date, pair => new List<Color>(pair.Value));
        Invalidate();
    }

    private DateTime? HitDate(Point point)
    {
        if (Width <= 0 || Height <= HeaderHeight || point.X < 0 || point.X >= Width
            || point.Y < HeaderHeight || point.Y >= Height) return null;
        int column = point.X * 7 / Width;
        int row = (point.Y - HeaderHeight) * 6 / (Height - HeaderHeight);
        return FirstVisibleDate.AddDays(row * 7 + column);
    }

    protected override void OnMouseDown(MouseEventArgs e)
    {
        base.OnMouseDown(e);
        if (e.Button != MouseButtons.Left || HitDate(e.Location) is not DateTime date) return;
        SelectedDate = date;
        Invalidate();
        SelectedDateChanged?.Invoke(this, EventArgs.Empty);
    }

    protected override void OnMouseDoubleClick(MouseEventArgs e)
    {
        base.OnMouseDoubleClick(e);
        if (e.Button != MouseButtons.Left || HitDate(e.Location) is not DateTime date) return;
        SelectedDate = date;
        Invalidate();
        SelectedDateChanged?.Invoke(this, EventArgs.Empty);
        DateDoubleClicked?.Invoke(this, EventArgs.Empty);
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        if (Width < 7 || Height <= HeaderHeight) return;
        try
        {
            Graphics graphics = e.Graphics;
            graphics.SmoothingMode = SmoothingMode.AntiAlias;
            graphics.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;
            using Font text = new Font("Segoe UI", 9F);
            using Font bold = new Font("Segoe UI", 9F, FontStyle.Bold);
            using Pen lines = new Pen(Color.FromArgb(229, 231, 235));
            using Pen todayBorder = new Pen(Accent, 2);
            using SolidBrush selected = new SolidBrush(Color.FromArgb(248, 232, 238));
            using StringFormat centered = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
            string[] headings = { "Mon", "Tue", "Wed", "Thu", "Fri", "Sat", "Sun" };
            float cellWidth = Width / 7F;
            float cellHeight = (Height - HeaderHeight) / 6F;
            for (int column = 0; column < 7; column++)
                graphics.DrawString(headings[column], bold, Brushes.DimGray,
                    new RectangleF(column * cellWidth, 0, cellWidth, HeaderHeight), centered);

            for (int index = 0; index < 42; index++)
            {
                DateTime date = FirstVisibleDate.AddDays(index);
                RectangleF cell = new RectangleF(index % 7 * cellWidth,
                    HeaderHeight + index / 7 * cellHeight, cellWidth, cellHeight);
                GraphicsState state = graphics.Save();
                graphics.SetClip(cell, CombineMode.Intersect);
                if (date == SelectedDate) graphics.FillRectangle(selected, cell);
                graphics.DrawRectangle(lines, cell.X, cell.Y, cell.Width, cell.Height);
                graphics.DrawString(date.Day.ToString(), text,
                    date.Month == month.Month && date.Year == month.Year ? Brushes.Black : Brushes.DarkGray,
                    cell.X + 7, cell.Y + 6);
                if (date == DateTime.Today && cellWidth > 6 && cellHeight > 6)
                    graphics.DrawRectangle(todayBorder, cell.X + 2, cell.Y + 2, cell.Width - 4, cell.Height - 4);

                if (dots.TryGetValue(date, out List<Color>? colors))
                {
                    // Four colored markers plus an overflow count fit inside a normal day cell.
                    float dotSize = Math.Min(6, cellWidth / 12);
                    for (int dot = 0; dot < Math.Min(4, colors.Count); dot++)
                    {
                        using SolidBrush brush = new SolidBrush(colors[dot]);
                        graphics.FillEllipse(brush, cell.X + 7 + dot * (dotSize + 3), cell.Bottom - 15, dotSize, dotSize);
                    }
                    if (colors.Count > 4)
                        graphics.DrawString($"+{colors.Count - 4}", text, Brushes.DimGray,
                            cell.X + 7 + 4 * (dotSize + 3), cell.Bottom - 20);
                }
                graphics.Restore(state);
            }
        }
        catch (Exception exception)
        {
            Debug.WriteLine(exception);
            e.Graphics.DrawString("Calendar unavailable. Please reopen this page.", Font, Brushes.DimGray, ClientRectangle);
        }
    }
}
