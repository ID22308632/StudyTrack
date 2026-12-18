using System.Diagnostics;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
using StudyTrack.Helpers;

namespace StudyTrack.Forms;

/// <summary>
/// Paints a six-week month view using only the dates and colors supplied by its parent.
/// </summary>
public class CalendarGrid : Control
{
    private const int HeaderHeight = 32;
    private DateTime month = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
    private Dictionary<DateTime, List<Color>> dots = new();

    public DateTime SelectedDate { get; private set; } = DateTime.Today;
    public DateTime FirstVisibleDate => month.AddDays(-((int)month.DayOfWeek + 6) % 7);
    public event EventHandler? SelectedDateChanged;
    public event EventHandler? DateDoubleClicked;

    public CalendarGrid()
    {
        DoubleBuffered = true;
        ResizeRedraw = true;
        Font = AppFonts.Create(AppFonts.Body, 9F);
        ThemeManager.Apply(this);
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
        ThemePalette palette = ThemeManager.Current;
        using SolidBrush muted = new SolidBrush(palette.DrawingMutedText);
        try
        {
            Graphics graphics = e.Graphics;
            graphics.SmoothingMode = SmoothingMode.AntiAlias;
            graphics.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;
            using Font text = AppFonts.Create(AppFonts.Body, 9F);
            using Font bold = AppFonts.Create(AppFonts.Body, 9F, FontStyle.Bold);
            using Pen lines = new Pen(palette.DrawingLine);
            using Pen todayBorder = new Pen(palette.AccentOnPanel, 2);
            using SolidBrush selected = new SolidBrush(palette.SelectedDayBack);
            using SolidBrush adjacentMonth = new SolidBrush(palette.WindowBack);
            using SolidBrush dayNumber = new SolidBrush(ForeColor);
            using StringFormat centered = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
            string[] headings = { "Mon", "Tue", "Wed", "Thu", "Fri", "Sat", "Sun" };
            float cellWidth = Width / 7F;
            float cellHeight = (Height - HeaderHeight) / 6F;
            for (int column = 0; column < 7; column++)
                graphics.DrawString(headings[column], bold, muted,
                    new RectangleF(column * cellWidth, 0, cellWidth, HeaderHeight), centered);

            for (int index = 0; index < 42; index++)
            {
                DateTime date = FirstVisibleDate.AddDays(index);
                bool inMonth = date.Month == month.Month && date.Year == month.Year;
                RectangleF cell = new RectangleF(index % 7 * cellWidth,
                    HeaderHeight + index / 7 * cellHeight, cellWidth, cellHeight);
                GraphicsState state = graphics.Save();
                graphics.SetClip(cell, CombineMode.Intersect);
                // Selection takes precedence even for a day in a neighbouring month.
                if (date == SelectedDate) graphics.FillRectangle(selected, cell);
                else if (!inMonth) graphics.FillRectangle(adjacentMonth, cell);
                graphics.DrawRectangle(lines, cell.X, cell.Y, cell.Width, cell.Height);
                graphics.DrawString(date.Day.ToString(), text, inMonth ? dayNumber : muted,
                    cell.X + 7, cell.Y + 6);
                if (date == DateTime.Today && cellWidth > 6 && cellHeight > 6)
                    graphics.DrawRectangle(todayBorder, cell.X + 2, cell.Y + 2, cell.Width - 4, cell.Height - 4);

                if (dots.TryGetValue(date, out List<Color>? colors))
                {
                    // Four course markers plus an overflow count fit inside a normal day cell.
                    // Same marker style as the lists, slightly smaller to fit the cell.
                    int markerSize = (int)Math.Min(LogicalToDeviceUnits(9), cellWidth / 10);
                    int gap = LogicalToDeviceUnits(3);
                    int top = (int)cell.Bottom - markerSize - LogicalToDeviceUnits(7);
                    for (int marker = 0; marker < Math.Min(4, colors.Count); marker++)
                    {
                        Rectangle bounds = new Rectangle((int)cell.X + 7 + marker * (markerSize + gap), top, markerSize, markerSize);
                        CourseDisplay.DrawMarker(graphics, bounds, colors[marker]);
                    }
                    if (colors.Count > 4)
                        graphics.DrawString($"+{colors.Count - 4}", text, muted,
                            cell.X + 7 + 4 * (markerSize + gap), top - LogicalToDeviceUnits(4));
                }
                graphics.Restore(state);
            }
        }
        catch (Exception exception)
        {
            Debug.WriteLine(exception);
            e.Graphics.DrawString("Calendar unavailable. Please reopen this page.", Font, muted, ClientRectangle);
        }
    }
}
