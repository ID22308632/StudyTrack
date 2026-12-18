using System.ComponentModel;
using System.Diagnostics;
using System.Drawing.Drawing2D;
using StudyTrack.Helpers;
using StudyTrack.Models;

namespace StudyTrack.Forms;

/// <summary>
/// Presents a month and its selected day's assignments using the shared services.
/// </summary>
public partial class CalendarControl : UserControl
{
    private DateTime displayedMonth = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
    private DateTime selectedDate = DateTime.Today;
    private List<Assignment> visibleAssignments = new();
    private Dictionary<int, Course> courses = new();
    private bool needsRefresh = true;

    public CalendarControl()
    {
        InitializeComponent();
    }

    private bool IsInDesigner => DesignMode || LicenseManager.UsageMode == LicenseUsageMode.Designtime;

    private void CalendarControl_Load(object? sender, EventArgs e)
    {
        if (!IsInDesigner && needsRefresh) RefreshMonth();
    }

    private void CalendarControl_VisibleChanged(object? sender, EventArgs e)
    {
        if (IsInDesigner) return;
        if (!Visible) needsRefresh = true;
        else if (IsHandleCreated && needsRefresh) RefreshMonth();
    }

    private void RefreshMonth()
    {
        needsRefresh = false;
        try
        {
            monthLabel.Text = displayedMonth.ToString("MMMM yyyy");
            calendarGrid.SetData(displayedMonth, selectedDate, new Dictionary<DateTime, List<CalendarEntry>>());
            DateTime start = calendarGrid.FirstVisibleDate;
            // Include adjacent-month cells and every time on the last visible date.
            visibleAssignments = AppServices.AssignmentService.GetDueBetween(start, start.AddDays(42).AddTicks(-1));
            courses = AppServices.CourseService.GetAll().ToDictionary(course => course.Id);

            // Group the deadlines by day, in time order, ready for the grid to draw.
            Dictionary<DateTime, List<CalendarEntry>> deadlines = visibleAssignments
                .OrderBy(assignment => assignment.DueDate).ThenBy(assignment => assignment.Id)
                .GroupBy(assignment => assignment.DueDate.Date)
                .ToDictionary(group => group.Key, group => group.Select(assignment => new CalendarEntry(
                    assignment.Title,
                    CourseDisplay.ParseColor(courses.GetValueOrDefault(assignment.CourseId)?.ColorHex),
                    assignment.Status == Status.Completed)).ToList());
            calendarGrid.SetData(displayedMonth, selectedDate, deadlines);
            RefreshSelectedDay();
        }
        catch (Exception exception)
        {
            dailyListBox.Items.Clear();
            emptyDayLabel.Text = "Calendar unavailable. Please reopen this page.";
            emptyDayLabel.Visible = true;
            dailyListBox.Visible = false;
            ShowError(exception);
        }
    }

    private void RefreshSelectedDay()
    {
        try
        {
            dayTitleLabel.Text = selectedDate.ToString("dddd d MMMM");
            dailyListBox.Items.Clear();
            // Selecting which loaded rows to display is a view operation.
            foreach (Assignment assignment in visibleAssignments.Where(item => item.DueDate.Date == selectedDate)
                .OrderBy(item => item.DueDate).ThenBy(item => item.Id))
            {
                courses.TryGetValue(assignment.CourseId, out Course? course);
                dailyListBox.Items.Add(new DayItem(assignment, course?.Name ?? "Unknown course",
                    CourseDisplay.ParseColor(course?.ColorHex), AppServices.AssignmentService.GetUrgencyLabel(assignment)));
            }

            string count = AssignmentDisplay.FormatDeadlineCount(dailyListBox.Items.Count);
            daySummaryLabel.Text = selectedDate == DateTime.Today ? "Today · " + count : count;
            emptyDayLabel.Text = "Nothing due on this day";
            emptyDayLabel.Visible = dailyListBox.Items.Count == 0;
            dailyListBox.Visible = dailyListBox.Items.Count > 0;
        }
        catch (Exception exception) { ShowError(exception); }
    }

    private void CalendarGrid_SelectedDateChanged(object? sender, EventArgs e)
    {
        selectedDate = calendarGrid.SelectedDate;
        RefreshSelectedDay();
    }

    private void PreviousButton_Click(object? sender, EventArgs e) => MoveMonth(-1);
    private void NextButton_Click(object? sender, EventArgs e) => MoveMonth(1);

    private void MoveMonth(int offset)
    {
        try
        {
            displayedMonth = displayedMonth.AddMonths(offset);
            selectedDate = displayedMonth;
            RefreshMonth();
        }
        catch (Exception exception) { ShowError(exception); }
    }

    private void TodayButton_Click(object? sender, EventArgs e)
    {
        selectedDate = DateTime.Today;
        displayedMonth = new DateTime(selectedDate.Year, selectedDate.Month, 1);
        RefreshMonth();
    }

    private void AddButton_Click(object? sender, EventArgs e) => OpenAssignment(null);
    private void CalendarGrid_DateDoubleClicked(object? sender, EventArgs e) => OpenAssignment(null);

    private void DailyListBox_MouseDoubleClick(object? sender, MouseEventArgs e)
    {
        // Ignore double-clicks in the empty area beneath the last list item.
        int index = dailyListBox.IndexFromPoint(e.Location);
        if (index >= 0 && dailyListBox.Items[index] is DayItem item) OpenAssignment(item.Assignment.Id);
    }

    private void OpenAssignment(int? assignmentId)
    {
        try
        {
            using AssignmentEditForm dialog = new AssignmentEditForm(assignmentId, initialDueDate: selectedDate);
            if (!dialog.LoadForDisplay(this)) return;
            dialog.ShowDialog(this);
            // Subtasks in Edit mode may have changed even if the dialog was cancelled.
            RefreshMonth();
        }
        catch (Exception exception) { ShowError(exception); }
    }

    private void DailyListBox_MeasureItem(object? sender, MeasureItemEventArgs e)
    {
        e.ItemHeight = Math.Min(255, LogicalToDeviceUnits(60));
    }

    // Each deadline: course marker, title, "Course · 23:59" underneath and an urgency badge.
    private void DailyListBox_DrawItem(object? sender, DrawItemEventArgs e)
    {
        if (e.Index < 0 || e.Index >= dailyListBox.Items.Count || dailyListBox.Items[e.Index] is not DayItem item) return;
        try
        {
            Graphics graphics = e.Graphics;
            graphics.SmoothingMode = SmoothingMode.AntiAlias;
            graphics.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;
            ThemePalette palette = ThemeManager.Current;
            bool selected = (e.State & DrawItemState.Selected) != 0;
            Rectangle bounds = e.Bounds;

            using (SolidBrush background = new SolidBrush(dailyListBox.BackColor))
                graphics.FillRectangle(background, bounds);
            if (selected)
            {
                RectangleF box = new RectangleF(bounds.X, bounds.Y + 2, bounds.Width - 1, bounds.Height - 4);
                using GraphicsPath shape = CardPanel.CreateRoundedRectangle(box, LogicalToDeviceUnits(6));
                using SolidBrush highlight = new SolidBrush(palette.SelectedDayBack);
                graphics.FillPath(highlight, shape);
            }
            else if (e.Index > 0)
            {
                using Pen line = new Pen(palette.DrawingLine);
                graphics.DrawLine(line, bounds.Left, bounds.Top, bounds.Right, bounds.Top);
            }

            int side = LogicalToDeviceUnits(8);
            int markerSize = LogicalToDeviceUnits(CourseDisplay.MarkerSize);
            CourseDisplay.DrawMarker(graphics, new Rectangle(bounds.Left + side,
                bounds.Top + (bounds.Height - markerSize) / 2, markerSize, markerSize), item.Color);

            using Font small = AppFonts.Create(AppFonts.Body, 9F);
            float badgeHeight = LogicalToDeviceUnits(24);
            float badgeWidth = Pill.MeasureWidth(graphics, item.Urgency, small, LogicalToDeviceUnits(10));
            RectangleF badge = new RectangleF(bounds.Right - side - badgeWidth, bounds.Top + (bounds.Height - badgeHeight) / 2F,
                badgeWidth, badgeHeight);
            Color badgeBack = selected ? palette.SelectedDayBack : dailyListBox.BackColor;
            Pill.Draw(graphics, badge, item.Urgency, small, AssignmentDisplay.GetUrgencyTone(item.Urgency), badgeBack);

            float textLeft = bounds.Left + side + markerSize + LogicalToDeviceUnits(10);
            float textWidth = Math.Max(1, badge.Left - LogicalToDeviceUnits(8) - textLeft);
            float titleHeight = dailyListBox.Font.GetHeight(graphics);
            float detailHeight = small.GetHeight(graphics);
            float top = bounds.Top + (bounds.Height - titleHeight - detailHeight) / 2;
            using StringFormat oneLine = new StringFormat
            {
                Trimming = StringTrimming.EllipsisCharacter,
                FormatFlags = StringFormatFlags.NoWrap
            };
            using SolidBrush titleBrush = new SolidBrush(palette.Text);
            using SolidBrush detailBrush = new SolidBrush(palette.MutedText);
            graphics.DrawString(item.Assignment.Title, dailyListBox.Font, titleBrush,
                new RectangleF(textLeft, top, textWidth, titleHeight), oneLine);
            string detail = $"{item.CourseName} · {AssignmentDisplay.FormatDueTime(item.Assignment.DueDate)}";
            graphics.DrawString(detail, small, detailBrush,
                new RectangleF(textLeft, top + titleHeight, textWidth, detailHeight), oneLine);
            e.DrawFocusRectangle();
        }
        catch (Exception exception) { Debug.WriteLine(exception); }
    }

    private void ShowError(Exception exception)
    {
        Debug.WriteLine(exception);
        MessageBox.Show(this, "We couldn't load or update the calendar. Please try again.",
            "StudyTrack", MessageBoxButtons.OK, MessageBoxIcon.Warning);
    }

    private sealed record DayItem(Assignment Assignment, string CourseName, Color Color, string Urgency)
    {
        public override string ToString() => Assignment.Title;
    }
}
