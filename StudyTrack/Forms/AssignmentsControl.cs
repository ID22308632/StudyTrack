using System.ComponentModel;
using System.Diagnostics;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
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
        ScaleColumnWidths();
        InitializeFilters();
    }

    private bool IsInDesigner => DesignMode || LicenseManager.UsageMode == LicenseUsageMode.Designtime;

    // Minimum column widths are set for 100% display scaling. Windows does not enlarge them
    // on a scaled display (such as 125%), so do it here to keep dates and badges readable.
    private void ScaleColumnWidths()
    {
        foreach (DataGridViewColumn column in assignmentsGrid.Columns)
        {
            column.MinimumWidth = LogicalToDeviceUnits(column.MinimumWidth);
        }
    }

    private void InitializeFilters()
    {
        // The first item of each drop-down says what it filters, so no separate labels are needed.
        courseFilterComboBox.Items.Add(new CourseFilterOption(null, AllCourses));
        statusFilterComboBox.Items.Add("All statuses");
        priorityFilterComboBox.Items.Add("All priorities");

        foreach (Status status in Enum.GetValues<Status>())
        {
            statusFilterComboBox.Items.Add(status);
        }

        foreach (Priority priority in Enum.GetValues<Priority>())
        {
            priorityFilterComboBox.Items.Add(priority);
        }

        sortComboBox.Items.AddRange(new object[] { "Sort: Due date", "Sort: Priority", "Sort: Most urgent" });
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
            courseFilterComboBox.Items.Add(new CourseFilterOption(null, AllCourses));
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
            ShowEmptyMessage("Assignments unavailable. Please open this page again.");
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
                    urgency,
                    AssignmentDisplay.FormatProgress(progress));

                // The cells keep plain text (for screen readers and copying); the
                // extra details used for drawing are kept in the cell tags.
                DataGridViewRow row = assignmentsGrid.Rows[index];
                row.Tag = assignment;
                row.Cells[titleColumn.Index].ToolTipText = assignment.Title;
                row.Cells[courseColumn.Index].Tag = CourseDisplay.ParseColor(course?.ColorHex);
                row.Cells[courseColumn.Index].ToolTipText = course?.Name ?? "Unknown course";
                row.Cells[progressColumn.Index].Tag = progress;
            }

            countLabel.Text = AssignmentDisplay.FormatCount(assignmentsGrid.Rows.Count);
            if (assignmentsGrid.Rows.Count == 0)
            {
                ShowEmptyMessage(HasFilters()
                    ? "No assignments match your search or filters."
                    : "No assignments yet. Use Add assignment to create one.");
            }
            else
            {
                emptyLabel.Visible = false;
                assignmentsGrid.Visible = true;
            }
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
            ShowEmptyMessage("Assignments unavailable. Please open this page again.");
            ShowError("We couldn't load your assignments.", exception);
        }
        finally
        {
            isRefreshing = false;
            assignmentsGrid.ResumeLayout();
        }
    }

    private const string AllCourses = "All courses";

    // True when the search box or any drop-down is narrowing the list.
    private bool HasFilters()
    {
        return searchTextBox.Text.Trim().Length > 0 || courseFilterComboBox.SelectedIndex > 0
            || statusFilterComboBox.SelectedIndex > 0 || priorityFilterComboBox.SelectedIndex > 0;
    }

    private void ShowEmptyMessage(string message)
    {
        countLabel.Text = AssignmentDisplay.FormatCount(0);
        emptyLabel.Text = message;
        emptyLabel.Visible = true;
        assignmentsGrid.Visible = false;
    }

    // Clicking anywhere in the rounded search box puts the cursor in it.
    private void SearchCard_Click(object? sender, EventArgs e)
    {
        searchTextBox.Focus();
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

    // Draws the cells that show more than plain text: two-line title and due date, the course
    // marker, a priority dot, the status badge and the subtask bar. Other cells draw normally.
    private void AssignmentsGrid_CellPainting(object? sender, DataGridViewCellPaintingEventArgs e)
    {
        if (e.RowIndex < 0 || e.ColumnIndex < 0 || e.Graphics is null || e.CellStyle is null) return;
        if (e.ColumnIndex == doneColumn.Index) return;
        DataGridViewRow row = assignmentsGrid.Rows[e.RowIndex];
        if (row.Tag is not Assignment assignment) return;

        try
        {
            e.Paint(e.ClipBounds, DataGridViewPaintParts.Background | DataGridViewPaintParts.Border
                | DataGridViewPaintParts.SelectionBackground);

            Graphics graphics = e.Graphics;
            graphics.SmoothingMode = SmoothingMode.AntiAlias;
            graphics.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;
            bool selected = (e.State & DataGridViewElementStates.Selected) != 0;
            Color back = selected ? e.CellStyle.SelectionBackColor : e.CellStyle.BackColor;
            ThemePalette palette = ThemeManager.Current;
            bool completed = assignment.Status == Status.Completed;
            Color textColor = completed ? palette.MutedText : palette.Text;
            Rectangle cell = e.CellBounds;
            Rectangle inner = new Rectangle(cell.Left + LogicalToDeviceUnits(6), cell.Top,
                Math.Max(1, cell.Width - LogicalToDeviceUnits(12)), cell.Height - 1);
            using Font small = AppFonts.Create(AppFonts.Body, 9F);

            if (e.ColumnIndex == titleColumn.Index)
            {
                DrawTwoLines(graphics, inner, assignment.Title, e.CellStyle.Font ?? Font, textColor,
                    assignment.Category.ToString(), small, palette.MutedText);
            }
            else if (e.ColumnIndex == courseColumn.Index)
            {
                Color color = row.Cells[e.ColumnIndex].Tag is Color courseColor ? courseColor : Color.Gray;
                int size = LogicalToDeviceUnits(CourseDisplay.MarkerSize);
                CourseDisplay.DrawMarker(graphics, new Rectangle(inner.Left, inner.Top + (inner.Height - size) / 2, size, size), color);
                int textLeft = size + LogicalToDeviceUnits(8);
                DrawOneLine(graphics, new Rectangle(inner.Left + textLeft, inner.Top, Math.Max(1, inner.Width - textLeft), inner.Height),
                    row.Cells[e.ColumnIndex].Value as string ?? string.Empty, e.CellStyle.Font ?? Font, textColor);
            }
            else if (e.ColumnIndex == dueDateColumn.Index)
            {
                DrawTwoLines(graphics, inner, AssignmentDisplay.FormatDueDay(assignment.DueDate, DateTime.Today),
                    e.CellStyle.Font ?? Font, textColor, AssignmentDisplay.FormatDueTime(assignment.DueDate), small, palette.MutedText);
            }
            else if (e.ColumnIndex == priorityColumn.Index)
            {
                Tone tone = AssignmentDisplay.GetPriorityTone(assignment.Priority);
                int dot = LogicalToDeviceUnits(8);
                using (SolidBrush dotBrush = new SolidBrush(palette.GetToneColor(tone)))
                    graphics.FillEllipse(dotBrush, inner.Left, inner.Top + (inner.Height - dot) / 2F, dot, dot);
                int textLeft = dot + LogicalToDeviceUnits(8);
                DrawOneLine(graphics, new Rectangle(inner.Left + textLeft, inner.Top, Math.Max(1, inner.Width - textLeft), inner.Height),
                    assignment.Priority.ToString(), e.CellStyle.Font ?? Font, textColor);
            }
            else if (e.ColumnIndex == urgencyColumn.Index)
            {
                string urgency = row.Cells[e.ColumnIndex].Value as string ?? string.Empty;
                float height = LogicalToDeviceUnits(24);
                float width = Math.Min(inner.Width, Pill.MeasureWidth(graphics, urgency, small, LogicalToDeviceUnits(10)));
                RectangleF badge = new RectangleF(inner.Left, inner.Top + (inner.Height - height) / 2F, width, height);
                Pill.Draw(graphics, badge, urgency, small, AssignmentDisplay.GetUrgencyTone(urgency), back);
            }
            else if (e.ColumnIndex == progressColumn.Index)
            {
                double progress = row.Cells[e.ColumnIndex].Tag is double value ? value : 0;
                string text = AssignmentDisplay.FormatProgress(progress);
                int textWidth = LogicalToDeviceUnits(40);
                int barHeight = LogicalToDeviceUnits(6);
                RectangleF track = new RectangleF(inner.Left, inner.Top + (inner.Height - barHeight) / 2F,
                    Math.Max(barHeight, inner.Width - textWidth - LogicalToDeviceUnits(6)), barHeight);
                using (GraphicsPath trackPath = CardPanel.CreateRoundedRectangle(track, barHeight / 2F))
                using (SolidBrush trackBrush = new SolidBrush(palette.DrawingLine))
                    graphics.FillPath(trackBrush, trackPath);
                if (progress > 0)
                {
                    RectangleF filled = track with { Width = Math.Max(barHeight, track.Width * (float)Math.Min(progress, 100) / 100) };
                    using GraphicsPath fillPath = CardPanel.CreateRoundedRectangle(filled, barHeight / 2F);
                    using SolidBrush fillBrush = new SolidBrush(palette.AccentOnPanel);
                    graphics.FillPath(fillBrush, fillPath);
                }
                DrawOneLine(graphics, new Rectangle((int)track.Right + LogicalToDeviceUnits(6), inner.Top, textWidth, inner.Height),
                    text, small, palette.MutedText);
            }
            else
            {
                return;
            }

            e.Handled = true;
        }
        catch (Exception exception)
        {
            Debug.WriteLine(exception);
        }
    }

    // One line of text, vertically centred, ending in "…" when it does not fit.
    private static void DrawOneLine(Graphics graphics, Rectangle bounds, string text, Font font, Color color)
    {
        using SolidBrush brush = new SolidBrush(color);
        using StringFormat format = new StringFormat
        {
            LineAlignment = StringAlignment.Center,
            Trimming = StringTrimming.EllipsisCharacter,
            FormatFlags = StringFormatFlags.NoWrap
        };
        graphics.DrawString(text, font, brush, bounds, format);
    }

    // A main line with a smaller grey line underneath, centred together in the cell.
    private static void DrawTwoLines(Graphics graphics, Rectangle bounds, string top, Font topFont, Color topColor,
        string bottom, Font bottomFont, Color bottomColor)
    {
        float topHeight = topFont.GetHeight(graphics);
        float bottomHeight = bottomFont.GetHeight(graphics);
        float y = bounds.Top + (bounds.Height - topHeight - bottomHeight) / 2;
        using StringFormat format = new StringFormat
        {
            Trimming = StringTrimming.EllipsisCharacter,
            FormatFlags = StringFormatFlags.NoWrap
        };
        using SolidBrush topBrush = new SolidBrush(topColor);
        using SolidBrush bottomBrush = new SolidBrush(bottomColor);
        graphics.DrawString(top, topFont, topBrush, new RectangleF(bounds.Left, y, bounds.Width, topHeight), format);
        graphics.DrawString(bottom, bottomFont, bottomBrush, new RectangleF(bounds.Left, y + topHeight, bounds.Width, bottomHeight), format);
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
