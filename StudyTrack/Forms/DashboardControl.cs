using System.ComponentModel;
using System.Diagnostics;
using StudyTrack.Helpers;
using StudyTrack.Models;

namespace StudyTrack.Forms;

/// <summary>
/// Presents dashboard statistics and deadlines supplied by the services.
/// </summary>
public partial class DashboardControl : UserControl
{
    private bool needsRefresh = true;
    private int? nextUpAssignmentId;
    private string nextUpUrgency = string.Empty;
    private int overdueCount;

    /// <summary>Raised when the user clicks "View all" next to the deadlines.</summary>
    public event EventHandler? ViewAllAssignmentsRequested;

    public DashboardControl()
    {
        InitializeComponent();
        ThemeManager.ThemeChanged += ThemeManager_ThemeChanged;
        Disposed += (_, _) => ThemeManager.ThemeChanged -= ThemeManager_ThemeChanged;
    }

    private bool IsInDesigner => DesignMode || LicenseManager.UsageMode == LicenseUsageMode.Designtime;

    private void DashboardControl_Load(object? sender, EventArgs e)
    {
        if (!IsInDesigner && needsRefresh) RefreshDashboard();
    }

    private void DashboardControl_VisibleChanged(object? sender, EventArgs e)
    {
        if (IsInDesigner) return;
        if (!Visible)
        {
            needsRefresh = true;
        }
        else if (IsHandleCreated && needsRefresh)
        {
            RefreshDashboard();
        }
    }

    private void RefreshDashboard()
    {
        needsRefresh = false;
        try
        {
            // Every number is calculated by the services; this page only arranges them.
            DateTime now = DateTime.Now;
            int total = AppServices.StatsService.GetTotalTaskCount();
            int dueThisWeek = AppServices.StatsService.GetDueThisWeekCount();
            overdueCount = AppServices.StatsService.GetOverdueCount();
            double completed = AppServices.StatsService.GetCompletionRate();
            var completionCounts = AppServices.StatsService.GetCompletionCounts();
            Dictionary<int, Course> courses = AppServices.CourseService.GetAll().ToDictionary(course => course.Id);

            greetingLabel.Text = DashboardDisplay.GetGreeting(now);
            dateSummaryLabel.Text = DashboardDisplay.GetDateSummary(now, dueThisWeek);
            studyLabel.Text = DashboardDisplay.FormatStudyToday(AppServices.StatsService.GetStudyMinutesOn(now));

            ShowNextUp(AppServices.StatsService.GetNextDeadlines(1).FirstOrDefault(), courses, now);

            totalValueLabel.Text = total.ToString();
            dueValueLabel.Text = dueThisWeek.ToString();
            overdueValueLabel.Text = overdueCount.ToString();
            completedValueLabel.Text = $"{completed:0.#}%";

            deadlineList.EmptyText = "No upcoming deadlines";
            deadlineList.SetData(AppServices.StatsService.GetPendingDeadlines(5)
                .Select(assignment => CreateDeadlineRow(assignment, courses, now)));

            tasksPerCourseChart.SetData(courses.Values.OrderBy(course => course.Name).ToList(),
                AppServices.StatsService.GetTasksPerCourse());
            completionDonutChart.SetData(completionCounts.Completed, completionCounts.Pending);
        }
        catch (Exception exception)
        {
            Debug.WriteLine(exception);
            nextUpAssignmentId = null;
            nextUpUrgency = string.Empty;
            overdueCount = 0;
            totalValueLabel.Text = dueValueLabel.Text = overdueValueLabel.Text = completedValueLabel.Text = "—";
            deadlineList.EmptyText = "Dashboard unavailable. Please open this page again.";
            deadlineList.SetData(Array.Empty<BadgeListRow>());
            tasksPerCourseChart.SetData(Array.Empty<Course>(), new Dictionary<int, int>());
            completionDonutChart.SetData(0, 0);
            MessageBox.Show(this, "We couldn't load your dashboard. Please try opening this page again.",
                "StudyTrack", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        ApplyDynamicColors();
    }

    /// <summary>
    /// Fills the "Next up" card, or shows a friendly message when nothing is due.
    /// </summary>
    private void ShowNextUp(Assignment? assignment, IReadOnlyDictionary<int, Course> courses, DateTime now)
    {
        nextUpAssignmentId = assignment?.Id;
        bool hasTask = assignment != null;
        nextUpCoursePanel.Visible = hasTask;
        nextUpProgressPanel.Visible = hasTask;
        nextUpDaysPanel.Visible = hasTask;

        if (assignment == null)
        {
            nextUpUrgency = string.Empty;
            nextUpTitleLabel.Text = "You're all caught up";
            nextUpCard.AccentColor = ThemeManager.Current.Accent;
            return;
        }

        courses.TryGetValue(assignment.CourseId, out Course? course);
        Color courseColor = CourseDisplay.ParseColor(course?.ColorHex);
        nextUpTitleLabel.Text = assignment.Title;
        nextUpCourseLabel.Text = $"{course?.Name ?? "Unknown course"} · {assignment.Category}";
        nextUpCourseDot.MarkerColor = courseColor;
        nextUpCard.AccentColor = courseColor;

        List<SubTask> subTasks = AppServices.AssignmentService.GetSubTasks(assignment.Id);
        nextUpProgress.Value = AppServices.AssignmentService.GetSubTaskProgress(assignment.Id);
        nextUpSubtasksLabel.Text = DashboardDisplay.FormatSubtasks(subTasks.Count(item => item.IsDone), subTasks.Count);
        // Without subtasks an empty bar says nothing, so show only the text.
        bool hasSubTasks = subTasks.Count > 0;
        nextUpProgress.Visible = hasSubTasks;
        nextUpSubtasksLabel.Dock = hasSubTasks ? DockStyle.Right : DockStyle.Fill;
        nextUpSubtasksLabel.Padding = hasSubTasks ? new Padding(12, 0, 0, 0) : new Padding(0);

        int days = AppServices.AssignmentService.GetDaysUntilDue(assignment, now);
        var (value, caption) = DashboardDisplay.GetDaysLeft(days, assignment.DueDate);
        daysValueLabel.Text = value;
        daysCaptionLabel.Text = caption;
        nextUpUrgency = AppServices.AssignmentService.GetUrgencyLabel(assignment);
    }

    private static BadgeListRow CreateDeadlineRow(Assignment assignment, IReadOnlyDictionary<int, Course> courses, DateTime now)
    {
        courses.TryGetValue(assignment.CourseId, out Course? course);
        int days = AppServices.AssignmentService.GetDaysUntilDue(assignment, now);
        var (badge, kind) = DashboardDisplay.GetDueBadge(days, assignment.DueDate);
        return new BadgeListRow(assignment.Title, course?.Name ?? "Unknown course",
            CourseDisplay.ParseColor(course?.ColorHex), badge, DashboardDisplay.GetBadgeTone(kind));
    }

    /// <summary>
    /// Colours that depend on the data as well as the theme. Called after each refresh
    /// and after the theme changes (ThemeManager has already recoloured the rest).
    /// </summary>
    private void ApplyDynamicColors()
    {
        ThemePalette palette = ThemeManager.Current;
        daysValueLabel.ForeColor = palette.GetUrgencyText(nextUpUrgency);
        overdueValueLabel.ForeColor = overdueCount > 0 ? palette.GetToneColor(Tone.Danger) : palette.Text;
        viewAllLink.LinkColor = palette.AccentOnPanel;
        viewAllLink.ActiveLinkColor = palette.AccentOnPanel;
        if (nextUpAssignmentId == null) nextUpCard.AccentColor = palette.AccentOnPanel;
    }

    private void ThemeManager_ThemeChanged(object? sender, EventArgs e)
    {
        if (!IsDisposed) ApplyDynamicColors();
    }

    private void OpenButton_Click(object? sender, EventArgs e)
    {
        if (nextUpAssignmentId is not int assignmentId) return;
        try
        {
            using AssignmentEditForm dialog = new AssignmentEditForm(assignmentId);
            if (!dialog.LoadForDisplay(this)) return;

            dialog.ShowDialog(this);
            // Subtask changes save immediately, so refresh even when the dialog is cancelled.
            RefreshDashboard();
        }
        catch (Exception exception)
        {
            Debug.WriteLine(exception);
            MessageBox.Show(this, "We couldn't open this assignment. Please try again.",
                "StudyTrack", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    private void ViewAllLink_LinkClicked(object? sender, LinkLabelLinkClickedEventArgs e)
    {
        ViewAllAssignmentsRequested?.Invoke(this, EventArgs.Empty);
    }
}
