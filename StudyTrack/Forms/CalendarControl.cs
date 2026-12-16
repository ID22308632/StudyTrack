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
            calendarGrid.SetData(displayedMonth, selectedDate, new Dictionary<DateTime, List<Color>>());
            DateTime start = calendarGrid.FirstVisibleDate;
            // Include adjacent-month cells and every time on the last visible date.
            visibleAssignments = AppServices.AssignmentService.GetDueBetween(start, start.AddDays(42).AddTicks(-1));
            courses = AppServices.CourseService.GetAll().ToDictionary(course => course.Id);
            Dictionary<DateTime, List<Color>> colors = visibleAssignments
                .GroupBy(assignment => assignment.DueDate.Date)
                .ToDictionary(group => group.Key, group => group.Select(assignment =>
                    ReadCourseColor(courses.GetValueOrDefault(assignment.CourseId)?.ColorHex)).ToList());
            calendarGrid.SetData(displayedMonth, selectedDate, colors);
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
            dayGroup.Text = selectedDate.ToString("ddd dd MMM yyyy");
            dailyListBox.Items.Clear();
            // Selecting which loaded rows to display is a view operation.
            foreach (Assignment assignment in visibleAssignments.Where(item => item.DueDate.Date == selectedDate)
                .OrderBy(item => item.DueDate).ThenBy(item => item.Id))
            {
                courses.TryGetValue(assignment.CourseId, out Course? course);
                dailyListBox.Items.Add(new DayItem(assignment, course?.Name ?? "Unknown course",
                    ReadCourseColor(course?.ColorHex), AppServices.AssignmentService.GetUrgencyLabel(assignment)));
            }

            emptyDayLabel.Text = "No deadlines on this day";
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
        e.ItemHeight = (dailyListBox.Font.Height + 4) * 3 + 12;
    }

    private void DailyListBox_DrawItem(object? sender, DrawItemEventArgs e)
    {
        if (e.Index < 0 || e.Index >= dailyListBox.Items.Count || dailyListBox.Items[e.Index] is not DayItem item) return;
        try
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            bool selected = (e.State & DrawItemState.Selected) != 0;
            ThemePalette palette = ThemeManager.Current;
            bool dark = palette == ThemePalette.Dark;
            Color highlight = dark ? Color.FromArgb(77, 42, 59) : Color.FromArgb(248, 232, 238);
            using SolidBrush background = new SolidBrush(selected ? highlight : dailyListBox.BackColor);
            using SolidBrush titleBrush = new SolidBrush(dark ? palette.Text : Color.Black);
            using SolidBrush detailBrush = new SolidBrush(dark ? palette.MutedText : Color.DimGray);
            using SolidBrush courseBrush = new SolidBrush(item.Color);
            using Font bold = new Font("Segoe UI", 9F, FontStyle.Bold);
            using StringFormat text = new StringFormat { Trimming = StringTrimming.EllipsisCharacter, FormatFlags = StringFormatFlags.NoWrap };
            int line = dailyListBox.Font.Height + 4;
            float x = e.Bounds.Left + 8;
            float y = e.Bounds.Top + 6;
            float width = Math.Max(1, e.Bounds.Width - 16);
            e.Graphics.FillRectangle(background, e.Bounds);
            e.Graphics.DrawString(item.Assignment.Title, bold, titleBrush, new RectangleF(x, y, width, line), text);
            e.Graphics.FillRectangle(courseBrush, x, y + line + 4, 9, 9);
            e.Graphics.DrawRectangle(Pens.Gray, x, y + line + 4, 9, 9);
            e.Graphics.DrawString(item.CourseName, dailyListBox.Font, detailBrush,
                new RectangleF(x + 16, y + line, Math.Max(1, width - 16), line), text);
            e.Graphics.DrawString(item.Assignment.DueDate.ToString("HH:mm"), dailyListBox.Font,
                detailBrush, new RectangleF(x, y + line * 2, 48, line), text);
            using SolidBrush urgencyBrush = new SolidBrush(palette.GetUrgencyText(item.Urgency));
            text.Alignment = StringAlignment.Far;
            e.Graphics.DrawString(item.Urgency, dailyListBox.Font, urgencyBrush,
                new RectangleF(x + 50, y + line * 2, Math.Max(1, width - 50), line), text);
            e.DrawFocusRectangle();
        }
        catch (Exception exception) { Debug.WriteLine(exception); }
    }

    private static Color ReadCourseColor(string? hex)
    {
        try { if (!string.IsNullOrWhiteSpace(hex)) return ColorTranslator.FromHtml(hex); }
        catch (Exception exception) { Debug.WriteLine(exception); }
        return Color.Gray;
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
