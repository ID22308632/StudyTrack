using System.Diagnostics;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
using StudyTrack.Helpers;

namespace StudyTrack.Forms;

/// <summary>One deadline shown in a calendar day, prepared by the page.</summary>
public sealed record CalendarEntry(string Title, Color CourseColor, bool IsDone);

/// <summary>
/// Paints a six-week month view using only the dates and deadlines supplied by its parent.
/// Each day shows its deadlines as small chips tinted with the course colour, with
/// "+2 more" when they do not all fit. Very small days fall back to course markers.
/// </summary>
public class CalendarGrid : Control
{
    private const int HeaderHeight = 32;
    private DateTime month = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
    private Dictionary<DateTime, List<CalendarEntry>> entries = new();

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
        IReadOnlyDictionary<DateTime, List<CalendarEntry>> deadlines)
    {
        month = new DateTime(displayedMonth.Year, displayedMonth.Month, 1);
        SelectedDate = selectedDate.Date;
        entries = deadlines.ToDictionary(pair => pair.Key.Date, pair => new List<CalendarEntry>(pair.Value));
        Invalidate();
    }

    private int ScaledHeaderHeight => LogicalToDeviceUnits(HeaderHeight);

    private DateTime? HitDate(Point point)
    {
        int header = ScaledHeaderHeight;
        if (Width <= 0 || Height <= header || point.X < 0 || point.X >= Width
            || point.Y < header || point.Y >= Height) return null;
        int column = point.X * 7 / Width;
        int row = (point.Y - header) * 6 / (Height - header);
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
        int header = ScaledHeaderHeight;
        if (Width < 7 || Height <= header) return;
        ThemePalette palette = ThemeManager.Current;
        using SolidBrush muted = new SolidBrush(palette.MutedText);
        try
        {
            Graphics graphics = e.Graphics;
            graphics.Clear(BackColor);
            graphics.SmoothingMode = SmoothingMode.AntiAlias;
            graphics.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;
            using Font dayFont = AppFonts.Create(AppFonts.Body, 9F);
            using Font todayFont = AppFonts.Create(AppFonts.Body, 9F, FontStyle.Bold);
            using Font headingFont = AppFonts.Create(AppFonts.Heading, 9F);
            using Font chipFont = AppFonts.Create(AppFonts.Body, 8.5F);
            using Font doneChipFont = AppFonts.Create(AppFonts.Body, 8.5F, FontStyle.Strikeout);
            using Pen lines = new Pen(palette.DrawingLine);
            using SolidBrush dayNumber = new SolidBrush(palette.Text);
            using SolidBrush faded = new SolidBrush(Color.FromArgb(120, palette.MutedText));
            using StringFormat centered = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };

            string[] headings = { "Mon", "Tue", "Wed", "Thu", "Fri", "Sat", "Sun" };
            float cellWidth = Width / 7F;
            float cellHeight = (Height - header) / 6F;
            for (int column = 0; column < 7; column++)
                graphics.DrawString(headings[column], headingFont, muted,
                    new RectangleF(column * cellWidth, 0, cellWidth, header), centered);

            // Thin lines between the days; the card around the grid draws the outer edge.
            for (int row = 0; row < 6; row++)
                graphics.DrawLine(lines, 0, header + row * cellHeight, Width, header + row * cellHeight);
            for (int column = 1; column < 7; column++)
                graphics.DrawLine(lines, column * cellWidth, header, column * cellWidth, Height);

            for (int index = 0; index < 42; index++)
            {
                DateTime date = FirstVisibleDate.AddDays(index);
                bool inMonth = date.Month == month.Month && date.Year == month.Year;
                RectangleF cell = new RectangleF(index % 7 * cellWidth,
                    header + index / 7 * cellHeight, cellWidth, cellHeight);
                GraphicsState state = graphics.Save();
                graphics.SetClip(cell, CombineMode.Intersect);

                // The selected day gets a soft teal box with a teal outline.
                if (date == SelectedDate)
                {
                    float inset = LogicalToDeviceUnits(3);
                    RectangleF box = RectangleF.Inflate(cell, -inset, -inset);
                    using GraphicsPath shape = CardPanel.CreateRoundedRectangle(box, LogicalToDeviceUnits(6));
                    using SolidBrush selectedBack = new SolidBrush(palette.SelectedDayBack);
                    using Pen selectedEdge = new Pen(palette.AccentOnPanel, LogicalToDeviceUnits(1) * 1.5F);
                    graphics.FillPath(selectedBack, shape);
                    graphics.DrawPath(selectedEdge, shape);
                }

                // Today's number sits in a filled teal circle.
                float numberLeft = cell.X + LogicalToDeviceUnits(6);
                float numberTop = cell.Y + LogicalToDeviceUnits(5);
                float circle = LogicalToDeviceUnits(24);
                RectangleF numberBox = new RectangleF(numberLeft, numberTop, circle, circle);
                if (date == DateTime.Today)
                {
                    using SolidBrush todayBrush = new SolidBrush(palette.Accent);
                    graphics.FillEllipse(todayBrush, numberBox);
                    graphics.DrawString(date.Day.ToString(), todayFont, Brushes.White, numberBox, centered);
                }
                else
                {
                    graphics.DrawString(date.Day.ToString(), dayFont, inMonth ? dayNumber : faded, numberBox, centered);
                }

                if (entries.TryGetValue(date, out List<CalendarEntry>? deadlines) && deadlines.Count > 0)
                {
                    RectangleF area = new RectangleF(cell.X + LogicalToDeviceUnits(4), numberBox.Bottom + LogicalToDeviceUnits(3),
                        cell.Width - LogicalToDeviceUnits(8), cell.Bottom - numberBox.Bottom - LogicalToDeviceUnits(7));
                    DrawDeadlines(graphics, area, deadlines, chipFont, doneChipFont, palette, muted);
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

    // Draws as many deadline chips as fit, then "+N more". Days too small for chips get markers.
    private void DrawDeadlines(Graphics graphics, RectangleF area, List<CalendarEntry> deadlines,
        Font chipFont, Font doneChipFont, ThemePalette palette, Brush muted)
    {
        float chipHeight = LogicalToDeviceUnits(20);
        float gap = LogicalToDeviceUnits(3);
        int fitting = (int)((area.Height + gap) / (chipHeight + gap));

        if (fitting < 1 || area.Width < LogicalToDeviceUnits(48))
        {
            // Too small for text: one course marker per deadline, like before.
            int size = (int)Math.Min(LogicalToDeviceUnits(9), Math.Max(4, area.Width / 6));
            int markerGap = LogicalToDeviceUnits(3);
            int top = (int)(area.Bottom - size);
            for (int index = 0; index < Math.Min(4, deadlines.Count); index++)
                CourseDisplay.DrawMarker(graphics, new Rectangle((int)area.X + index * (size + markerGap), top, size, size),
                    deadlines[index].CourseColor);
            return;
        }

        int shown = deadlines.Count <= fitting ? deadlines.Count : Math.Max(0, fitting - 1);
        using StringFormat oneLine = new StringFormat
        {
            LineAlignment = StringAlignment.Center,
            Trimming = StringTrimming.EllipsisCharacter,
            FormatFlags = StringFormatFlags.NoWrap
        };

        for (int index = 0; index < shown; index++)
        {
            CalendarEntry entry = deadlines[index];
            RectangleF chip = new RectangleF(area.X, area.Y + index * (chipHeight + gap), area.Width, chipHeight);
            using (GraphicsPath shape = CardPanel.CreateRoundedRectangle(chip, LogicalToDeviceUnits(4)))
            using (SolidBrush back = new SolidBrush(palette.GetTint(entry.CourseColor, BackColor)))
            {
                graphics.FillPath(back, shape);
            }

            // A short bar in the exact course colour on the left of the chip.
            float bar = LogicalToDeviceUnits(3);
            using (SolidBrush barBrush = new SolidBrush(entry.CourseColor))
                graphics.FillRectangle(barBrush, chip.X, chip.Y + LogicalToDeviceUnits(3), bar, chip.Height - LogicalToDeviceUnits(6));

            float textLeft = chip.X + bar + LogicalToDeviceUnits(5);
            using SolidBrush text = new SolidBrush(entry.IsDone ? palette.MutedText : palette.Text);
            graphics.DrawString(entry.Title, entry.IsDone ? doneChipFont : chipFont, text,
                new RectangleF(textLeft, chip.Y, Math.Max(1, chip.Right - textLeft - LogicalToDeviceUnits(3)), chip.Height), oneLine);
        }

        if (shown < deadlines.Count)
        {
            float top = area.Y + shown * (chipHeight + gap);
            graphics.DrawString($"+{deadlines.Count - shown} more", chipFont, muted,
                new RectangleF(area.X + LogicalToDeviceUnits(4), top, area.Width, chipHeight), oneLine);
        }
    }
}
