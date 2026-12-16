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

    public DashboardControl()
    {
        InitializeComponent();
        deadlinesGrid.CellFormatting += DeadlinesGrid_CellFormatting;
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
            // All totals and assignment ordering are calculated by StatsService.
            int total = AppServices.StatsService.GetTotalTaskCount();
            int dueThisWeek = AppServices.StatsService.GetDueThisWeekCount();
            int overdue = AppServices.StatsService.GetOverdueCount();
            double completed = AppServices.StatsService.GetCompletionRate();
            List<Assignment> deadlines = AppServices.StatsService.GetPendingDeadlines(5);
            Dictionary<int, Course> courses = AppServices.CourseService.GetAll()
                .ToDictionary(course => course.Id);
            Dictionary<int, int> tasksPerCourse = AppServices.StatsService.GetTasksPerCourse();
            var completionCounts = AppServices.StatsService.GetCompletionCounts();

            tasksPerCourseChart.SetData(courses.Values.OrderBy(course => course.Code).ToList(), tasksPerCourse);
            completionDonutChart.SetData(completionCounts.Completed, completionCounts.Pending);

            totalValueLabel.Text = total.ToString();
            dueValueLabel.Text = dueThisWeek.ToString();
            overdueValueLabel.Text = overdue.ToString();
            completedValueLabel.Text = $"{completed:0.#}%";
            deadlinesGrid.Rows.Clear();

            foreach (Assignment assignment in deadlines)
            {
                courses.TryGetValue(assignment.CourseId, out Course? course);
                string urgency = AppServices.AssignmentService.GetUrgencyLabel(assignment);
                int index = deadlinesGrid.Rows.Add(assignment.Title, course?.Name ?? "Unknown course",
                    assignment.DueDate, urgency);
                DataGridViewRow row = deadlinesGrid.Rows[index];
                row.Cells[courseColumn.Index].Tag = ReadCourseColor(course?.ColorHex);
                row.Cells[courseColumn.Index].ToolTipText = course?.Name ?? "Unknown course";
            }

            emptyDeadlinesLabel.Text = "No upcoming deadlines";
            emptyDeadlinesLabel.Visible = deadlines.Count == 0;
            deadlinesGrid.Visible = deadlines.Count > 0;
            deadlinesGrid.ClearSelection();
            deadlinesGrid.CurrentCell = null;
        }
        catch (Exception exception)
        {
            Debug.WriteLine(exception);
            tasksPerCourseChart.SetData(Array.Empty<Course>(), new Dictionary<int, int>());
            completionDonutChart.SetData(0, 0);
            totalValueLabel.Text = dueValueLabel.Text = overdueValueLabel.Text = completedValueLabel.Text = "—";
            deadlinesGrid.Rows.Clear();
            deadlinesGrid.Visible = false;
            emptyDeadlinesLabel.Text = "Dashboard unavailable. Please open this page again.";
            emptyDeadlinesLabel.Visible = true;
            MessageBox.Show(this, "We couldn't load your dashboard. Please try opening this page again.",
                "StudyTrack", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    private static Color ReadCourseColor(string? colorHex)
    {
        try
        {
            if (!string.IsNullOrWhiteSpace(colorHex)) return ColorTranslator.FromHtml(colorHex);
        }
        catch (Exception exception)
        {
            Debug.WriteLine(exception);
        }

        return Color.Gray;
    }

    private void DashboardControl_Resize(object? sender, EventArgs e)
    {
        // WinForms scales the minimum with the fixed rows. AutoScroll handles shorter windows.
        int height = Math.Max(mainLayout.MinimumSize.Height, ClientSize.Height - Padding.Vertical);
        if (mainLayout.Height != height)
            mainLayout.Height = height;
    }

    private void DeadlinesGrid_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
    {
        if (e.ColumnIndex == urgencyColumn.Index && e.Value is string urgency && e.CellStyle != null)
            e.CellStyle.ForeColor = ThemeManager.Current.GetUrgencyText(urgency);
    }

    private void DeadlinesGrid_CellPainting(object? sender, DataGridViewCellPaintingEventArgs e)
    {
        if (e.RowIndex < 0 || e.ColumnIndex != courseColumn.Index || e.Graphics is null) return;
        try
        {
            e.Paint(e.ClipBounds, DataGridViewPaintParts.All);
            Color color = deadlinesGrid.Rows[e.RowIndex].Cells[e.ColumnIndex].Tag is Color value ? value : Color.Gray;
            Rectangle square = new Rectangle(e.CellBounds.Left + 5, e.CellBounds.Top + (e.CellBounds.Height - 10) / 2, 10, 10);
            using SolidBrush brush = new SolidBrush(color);
            using Pen border = new Pen(Color.Gray);
            e.Graphics.FillRectangle(brush, square);
            e.Graphics.DrawRectangle(border, square);
            e.Handled = true;
        }
        catch (Exception exception)
        {
            Debug.WriteLine(exception);
        }
    }

    private void DeadlinesGrid_DataError(object? sender, DataGridViewDataErrorEventArgs e)
    {
        // Formatting errors must not escape the grid's event handler.
        e.ThrowException = false;
        Debug.WriteLine(e.Exception);
    }
}
