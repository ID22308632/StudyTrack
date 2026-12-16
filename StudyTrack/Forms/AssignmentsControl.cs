using System.ComponentModel;
using System.Diagnostics;
using StudyTrack.Helpers;
using StudyTrack.Models;

namespace StudyTrack.Forms;

/// <summary>
/// Displays assignments and sends user actions to the shared services.
/// </summary>
public partial class AssignmentsControl : UserControl
{
    private Dictionary<int, Course> coursesById = new Dictionary<int, Course>();
    private bool isLoaded;
    private bool isRefreshing;
    private bool refreshWhenShown;
    private bool hasShownGridError;

    public AssignmentsControl()
    {
        InitializeComponent();
        assignmentsGrid.CellFormatting += AssignmentsGrid_CellFormatting;
        InitializeFilters();
    }

    private bool IsInDesigner => DesignMode || LicenseManager.UsageMode == LicenseUsageMode.Designtime;

    private void InitializeFilters()
    {
        courseFilterComboBox.Items.Add(new CourseFilterOption(null, "All"));
        statusFilterComboBox.Items.Add("All");
        priorityFilterComboBox.Items.Add("All");

        foreach (Status status in Enum.GetValues<Status>())
        {
            statusFilterComboBox.Items.Add(status);
        }

        foreach (Priority priority in Enum.GetValues<Priority>())
        {
            priorityFilterComboBox.Items.Add(priority);
        }

        sortComboBox.Items.AddRange(new object[] { "Due date", "Priority", "Most urgent" });
        courseFilterComboBox.SelectedIndex = 0;
        statusFilterComboBox.SelectedIndex = 0;
        priorityFilterComboBox.SelectedIndex = 0;
        sortComboBox.SelectedIndex = 0;
    }

    private void AssignmentsControl_Load(object? sender, EventArgs e)
    {
        if (IsInDesigner) return;

        isLoaded = true;
        refreshWhenShown = false;
        RefreshPage();
    }

    private void AssignmentsControl_VisibleChanged(object? sender, EventArgs e)
    {
        if (IsInDesigner) return;

        if (!Visible)
        {
            refreshWhenShown = isLoaded;
        }
        else if (isLoaded && refreshWhenShown)
        {
            refreshWhenShown = false;
            RefreshPage();
        }
    }

    private void RefreshPage()
    {
        int? selectedCourseId = (courseFilterComboBox.SelectedItem as CourseFilterOption)?.Id;

        try
        {
            isRefreshing = true;
            List<Course> courses = AppServices.CourseService.GetAll();
            coursesById = courses.ToDictionary(course => course.Id);

            courseFilterComboBox.Items.Clear();
            courseFilterComboBox.Items.Add(new CourseFilterOption(null, "All"));
            courseFilterComboBox.SelectedIndex = 0;

            foreach (Course course in courses.OrderBy(course => course.Name))
            {
                int index = courseFilterComboBox.Items.Add(new CourseFilterOption(course.Id, course.Name));
                if (course.Id == selectedCourseId)
                {
                    courseFilterComboBox.SelectedIndex = index;
                }
            }
        }
        catch (Exception exception)
        {
            assignmentsGrid.Rows.Clear();
            countLabel.Text = "Assignments unavailable";
            ShowError("We couldn't load your courses and assignments.", exception);
            return;
        }
        finally
        {
            isRefreshing = false;
        }

        RefreshAssignments();
    }

    private void RefreshAssignments()
    {
        if (!isLoaded || isRefreshing || IsInDesigner) return;

        int? selectedId = GetSelectedAssignment()?.Id;
        int selectedColumn = assignmentsGrid.CurrentCell?.ColumnIndex ?? 0;
        assignmentsGrid.SuspendLayout();

        try
        {
            isRefreshing = true;
            hasShownGridError = false;
            string searchText = searchTextBox.Text.Trim();
            IEnumerable<Assignment> assignments = string.IsNullOrEmpty(searchText)
                ? AppServices.AssignmentService.GetAll()
                : AppServices.AssignmentService.Search(searchText);

            // These are display filters; validation and assignment rules remain in the services.
            int? courseId = (courseFilterComboBox.SelectedItem as CourseFilterOption)?.Id;
            if (courseId.HasValue)
            {
                assignments = assignments.Where(assignment => assignment.CourseId == courseId.Value);
            }

            if (statusFilterComboBox.SelectedItem is Status status)
            {
                assignments = assignments.Where(assignment => assignment.Status == status);
            }

            if (priorityFilterComboBox.SelectedItem is Priority priority)
            {
                assignments = assignments.Where(assignment => assignment.Priority == priority);
            }

            if (sortComboBox.SelectedIndex == 1)
            {
                assignments = assignments.OrderByDescending(assignment => assignment.Priority)
                    .ThenBy(assignment => assignment.DueDate).ThenBy(assignment => assignment.Id);
            }
            else if (sortComboBox.SelectedIndex == 2)
            {
                // Use the service's urgency order. Completed rows remain visible after ranked rows.
                List<Assignment> urgentAssignments = AppServices.AssignmentService.GetSortedByUrgency();
                Dictionary<int, int> ranks = new Dictionary<int, int>();
                for (int index = 0; index < urgentAssignments.Count; index++)
                {
                    ranks[urgentAssignments[index].Id] = index;
                }

                assignments = assignments.OrderBy(assignment => ranks.GetValueOrDefault(assignment.Id, int.MaxValue))
                    .ThenBy(assignment => assignment.DueDate).ThenBy(assignment => assignment.Id);
            }
            else
            {
                assignments = assignments.OrderBy(assignment => assignment.DueDate)
                    .ThenBy(assignment => assignment.Id);
            }

            assignmentsGrid.Rows.Clear();
            foreach (Assignment assignment in assignments)
            {
                coursesById.TryGetValue(assignment.CourseId, out Course? course);
                string urgency = AppServices.AssignmentService.GetUrgencyLabel(assignment);
                double progress = AppServices.AssignmentService.GetSubTaskProgress(assignment.Id);
                int index = assignmentsGrid.Rows.Add(
                    assignment.Status == Status.Completed,
                    assignment.Title,
                    course?.Name ?? "Unknown course",
                    assignment.DueDate,
                    assignment.Priority.ToString(),
                    assignment.Category.ToString(),
                    urgency,
                    $"{progress:0}%");

                DataGridViewRow row = assignmentsGrid.Rows[index];
                row.Tag = assignment;
                row.Cells[courseColumn.Index].Tag = GetCourseColor(course?.ColorHex);
                row.Cells[courseColumn.Index].ToolTipText = course?.Name ?? "Unknown course";
            }

            countLabel.Text = $"{assignmentsGrid.Rows.Count} assignments shown";
            assignmentsGrid.ClearSelection();
            assignmentsGrid.CurrentCell = null;

            // Keep the user's selection after a refresh, unless filters have hidden that row.
            foreach (DataGridViewRow row in assignmentsGrid.Rows)
            {
                if (row.Tag is Assignment assignment && assignment.Id == selectedId)
                {
                    assignmentsGrid.CurrentCell = row.Cells[selectedColumn];
                    row.Selected = true;
                    break;
                }
            }
        }
        catch (Exception exception)
        {
            assignmentsGrid.Rows.Clear();
            countLabel.Text = "Assignments unavailable";
            ShowError("We couldn't load your assignments.", exception);
        }
        finally
        {
            isRefreshing = false;
            assignmentsGrid.ResumeLayout();
        }
    }

    private void SearchTextBox_TextChanged(object? sender, EventArgs e)
    {
        RefreshAssignments();
    }

    private void Filters_SelectedIndexChanged(object? sender, EventArgs e)
    {
        RefreshAssignments();
    }

    private Assignment? GetSelectedAssignment()
    {
        return assignmentsGrid.SelectedRows.Count > 0
            ? assignmentsGrid.SelectedRows[0].Tag as Assignment
            : null;
    }

    private void AddButton_Click(object? sender, EventArgs e)
    {
        OpenAssignmentDialog(null);
    }

    private void EditButton_Click(object? sender, EventArgs e)
    {
        if (GetSelectedAssignment() is null)
        {
            ShowInformation("Please select an assignment to edit.");
            return;
        }

        OpenAssignmentDialog(GetSelectedAssignment()!.Id);
    }

    private void AssignmentsGrid_CellDoubleClick(object? sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex < 0 || e.ColumnIndex == doneColumn.Index) return;
        if (assignmentsGrid.Rows[e.RowIndex].Tag is Assignment assignment)
        {
            OpenAssignmentDialog(assignment.Id);
        }
    }

    private void OpenAssignmentDialog(int? assignmentId)
    {
        try
        {
            using AssignmentEditForm dialog = new AssignmentEditForm(assignmentId);
            if (!dialog.LoadForDisplay(this)) return;

            dialog.ShowDialog(this);
            // Edit-mode subtasks save immediately, even when the main dialog is cancelled.
            RefreshPage();
        }
        catch (Exception exception)
        {
            ShowError("We couldn't open the assignment editor.", exception);
        }
    }

    private void DeleteButton_Click(object? sender, EventArgs e)
    {
        Assignment? assignment = GetSelectedAssignment();
        if (assignment is null)
        {
            ShowInformation("Please select an assignment to delete.");
            return;
        }

        DialogResult answer = MessageBox.Show(this, "Are you sure?", "Delete assignment",
            MessageBoxButtons.YesNo, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2);
        if (answer != DialogResult.Yes) return;

        try
        {
            AppServices.AssignmentService.Delete(assignment.Id);
            RefreshPage();
        }
        catch (Exception exception)
        {
            ShowError("We couldn't delete the assignment.", exception);
        }
    }

    private void AssignmentsGrid_CellContentClick(object? sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex >= 0 && e.ColumnIndex == doneColumn.Index && !isRefreshing)
        {
            ChangeCompletion(e.RowIndex);
        }
    }

    private void AssignmentsGrid_KeyDown(object? sender, KeyEventArgs e)
    {
        if (e.KeyCode == Keys.Space && assignmentsGrid.CurrentCell?.ColumnIndex == doneColumn.Index
            && assignmentsGrid.CurrentRow is not null && !isRefreshing)
        {
            e.Handled = true;
            e.SuppressKeyPress = true;
            ChangeCompletion(assignmentsGrid.CurrentRow.Index);
        }
    }

    private void ChangeCompletion(int rowIndex)
    {
        if (assignmentsGrid.Rows[rowIndex].Tag is not Assignment displayedAssignment) return;

        try
        {
            Assignment? assignment = AppServices.AssignmentService.GetById(displayedAssignment.Id);
            if (assignment is null)
            {
                ShowInformation("The selected assignment no longer exists.");
                RefreshPage();
                return;
            }

            if (assignment.Status == Status.Completed)
            {
                // Map the unchecked input back to an open assignment; the service validates the save.
                assignment.Status = Status.Open;
                assignment.CompletedDate = null;
                AppServices.AssignmentService.Update(assignment);
            }
            else
            {
                AppServices.AssignmentService.MarkCompleted(assignment.Id);
            }

            RefreshPage();
        }
        catch (Exception exception)
        {
            ShowError("We couldn't change the assignment's completion status.", exception);
        }
    }

    private void AssignmentsGrid_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
    {
        // Format at display time so a theme change also updates existing rows.
        if (e.RowIndex < 0 || e.RowIndex >= assignmentsGrid.Rows.Count || e.CellStyle is null) return;
        string? urgency = assignmentsGrid.Rows[e.RowIndex].Cells[urgencyColumn.Index].Value as string;
        bool dark = ThemeManager.Current == ThemePalette.Dark;
        switch (urgency)
        {
            case "Overdue":
                e.CellStyle.BackColor = dark ? Color.FromArgb(88, 40, 46) : Color.FromArgb(253, 232, 232);
                e.CellStyle.ForeColor = dark ? ThemeManager.Current.Text : Color.FromArgb(120, 26, 26);
                break;
            case "Due Today":
            case "Due Soon":
                e.CellStyle.BackColor = dark ? Color.FromArgb(86, 56, 27) : Color.FromArgb(255, 243, 224);
                e.CellStyle.ForeColor = dark ? ThemeManager.Current.Text : Color.FromArgb(112, 63, 0);
                break;
            case "Completed":
                e.CellStyle.BackColor = dark ? Color.FromArgb(30, 70, 50) : Color.FromArgb(232, 245, 233);
                e.CellStyle.ForeColor = dark ? ThemeManager.Current.Text : Color.FromArgb(22, 83, 36);
                break;
        }
    }

    private static Color GetCourseColor(string? colorHex)
    {
        try
        {
            if (!string.IsNullOrWhiteSpace(colorHex))
            {
                Color color = ColorTranslator.FromHtml(colorHex);
                if (!color.IsEmpty) return color;
            }
        }
        catch (Exception exception)
        {
            // A bad color must not prevent the assignments from being displayed.
            Debug.WriteLine(exception);
        }

        return Color.Gray;
    }

    private void AssignmentsGrid_CellPainting(object? sender, DataGridViewCellPaintingEventArgs e)
    {
        if (e.RowIndex < 0 || e.ColumnIndex != courseColumn.Index || e.Graphics is null) return;

        try
        {
            e.Paint(e.ClipBounds, DataGridViewPaintParts.All);
            Color color = assignmentsGrid.Rows[e.RowIndex].Cells[e.ColumnIndex].Tag is Color courseColor
                ? courseColor : Color.Gray;
            Rectangle square = new Rectangle(e.CellBounds.Left + 6, e.CellBounds.Top + (e.CellBounds.Height - 10) / 2, 10, 10);
            using SolidBrush brush = new SolidBrush(color);
            using Pen border = new Pen(Color.FromArgb(110, 110, 110));
            e.Graphics.FillRectangle(brush, square);
            e.Graphics.DrawRectangle(border, square);
            e.Handled = true;
        }
        catch (Exception exception)
        {
            Debug.WriteLine(exception);
        }
    }

    private void AssignmentsGrid_DataError(object? sender, DataGridViewDataErrorEventArgs e)
    {
        e.ThrowException = false;
        Debug.WriteLine(e.Exception);
        if (!hasShownGridError)
        {
            hasShownGridError = true;
            ShowInformation("Some assignment details couldn't be displayed. Please try opening this page again.");
        }
    }

    private void ShowInformation(string message)
    {
        MessageBox.Show(this, message, "StudyTrack", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    private void ShowError(string message, Exception exception)
    {
        Debug.WriteLine(exception);
        string friendlyMessage = exception is ValidationException ? exception.Message : message + "\nPlease try again.";
        MessageBox.Show(this, friendlyMessage, "StudyTrack", MessageBoxButtons.OK, MessageBoxIcon.Warning);
    }

    private sealed class CourseFilterOption
    {
        public int? Id { get; }
        public string Name { get; }

        public CourseFilterOption(int? id, string name)
        {
            Id = id;
            Name = name;
        }

        public override string ToString() => Name;
    }
}
