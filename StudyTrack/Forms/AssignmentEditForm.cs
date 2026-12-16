using System.Diagnostics;
using StudyTrack.Helpers;
using StudyTrack.Models;
using StudyTrack.Services;

namespace StudyTrack.Forms;

/// <summary>
/// Collects assignment input and delegates validation and saving to the services.
/// </summary>
public partial class AssignmentEditForm : Form
{
    private readonly int? assignmentId;
    private readonly DateTime? initialDueDate;
    private readonly List<SubTask> pendingSubTasks = new List<SubTask>();
    private readonly Dictionary<string, Control> validationFields;
    private Assignment loadedAssignment = new Assignment();
    private bool isLoading;
    private bool isPrepared;
    private bool hasValidationErrors;
    private bool requiresHoursCorrection;

    public AssignmentEditForm()
    {
        InitializeComponent();
        estimatedHoursNumeric.Maximum = Assignment.MaxEstimatedHours;
        priorityComboBox.Items.AddRange(Enum.GetValues<Priority>().Cast<object>().ToArray());
        categoryComboBox.Items.AddRange(Enum.GetValues<Category>().Cast<object>().ToArray());
        statusComboBox.Items.AddRange(Enum.GetValues<Status>().Cast<object>().ToArray());

        validationFields = new Dictionary<string, Control>
        {
            [nameof(Assignment.Title)] = titleTextBox,
            [nameof(Assignment.CourseId)] = courseComboBox,
            [nameof(Assignment.DueDate)] = dueDatePicker,
            [nameof(Assignment.EstimatedHours)] = estimatedHoursNumeric
        };
        ThemeManager.Apply(this);
    }

    public AssignmentEditForm(int? assignmentId, DateTime? initialDueDate = null) : this()
    {
        this.assignmentId = assignmentId;
        this.initialDueDate = initialDueDate;
    }

    /// <summary>
    /// Loads data before ShowDialog, so missing courses never open an unusable dialog.
    /// </summary>
    public bool LoadForDisplay(IWin32Window owner)
    {
        try
        {
            isLoading = true;
            List<Course> courses = AppServices.CourseService.GetAll();
            if (courses.Count == 0)
            {
                MessageBox.Show(owner, "Please add a course before creating or editing an assignment.",
                    "StudyTrack", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return false;
            }

            Assignment? assignment = assignmentId.HasValue
                ? AppServices.AssignmentService.GetById(assignmentId.Value)
                : AppServices.AssignmentService.CreateNewAssignment();
            if (assignment is null)
            {
                MessageBox.Show(owner, "This assignment no longer exists.", "StudyTrack",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return false;
            }

            // A calendar selection supplies only the date; preserve the service's default time.
            if (!assignmentId.HasValue && initialDueDate.HasValue)
                assignment.DueDate = initialDueDate.Value.Date.Add(assignment.DueDate.TimeOfDay);

            loadedAssignment = assignment;
            Text = assignmentId.HasValue ? "Edit Assignment" : "Add Assignment";
            titleTextBox.Text = assignment.Title;
            descriptionTextBox.Text = assignment.Description;
            courseComboBox.DataSource = courses.OrderBy(course => course.Name).ToList();
            if (assignmentId.HasValue)
                courseComboBox.SelectedValue = assignment.CourseId;
            else
                courseComboBox.SelectedIndex = -1;

            dueDatePicker.Value = assignment.DueDate.Date;
            dueTimePicker.Value = assignment.DueDate;
            priorityComboBox.SelectedItem = assignment.Priority;
            categoryComboBox.SelectedItem = assignment.Category;
            statusComboBox.SelectedItem = assignment.Status;

            // Check before converting. Some old values are too large even for decimal.
            requiresHoursCorrection = !AssignmentService.IsSupportedEstimate(assignment.EstimatedHours);
            estimatedHoursNumeric.Value = requiresHoursCorrection ? 0M : Convert.ToDecimal(assignment.EstimatedHours);
            replaceHoursCheckBox.Checked = false;
            replaceHoursCheckBox.Visible = requiresHoursCorrection;

            pendingSubTasks.Clear();
            subTasksCheckedListBox.Items.Clear();
            if (assignmentId.HasValue)
            {
                foreach (SubTask subTask in AppServices.AssignmentService.GetSubTasks(assignmentId.Value))
                {
                    subTasksCheckedListBox.Items.Add(subTask, subTask.IsDone);
                }
            }

            errorProvider.Clear();
            hasValidationErrors = false;
            isPrepared = true;
            UpdateRemoveButton();
            if (requiresHoursCorrection)
            {
                MessageBox.Show(owner,
                    $"The stored estimate ({assignment.EstimatedHours} hours) is outside the supported range " +
                    $"of 0 to {Assignment.MaxEstimatedHours:N0} hours.\n\n" +
                    "The editor shows zero for now. Enter the correct hours and check the replacement box " +
                    "before saving, or cancel to keep the original estimate.",
                    "Check estimated hours", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            return true;
        }
        catch (Exception exception)
        {
            ShowError("We couldn't open the assignment.", exception, owner);
            return false;
        }
        finally
        {
            isLoading = false;
        }
    }

    private Assignment ReadFields()
    {
        // Map controls to a fresh model so Cancel does not change the loaded assignment.
        return new Assignment
        {
            Id = loadedAssignment.Id,
            Title = titleTextBox.Text.Trim(),
            Description = descriptionTextBox.Text,
            CourseId = (courseComboBox.SelectedItem as Course)?.Id ?? 0,
            DueDate = dueDatePicker.Value.Date.Add(dueTimePicker.Value.TimeOfDay),
            Priority = priorityComboBox.SelectedItem is Priority priority ? priority : Priority.Medium,
            Category = categoryComboBox.SelectedItem is Category category ? category : Category.Homework,
            Status = statusComboBox.SelectedItem is Status status ? status : Status.Open,
            EstimatedHours = decimal.ToDouble(estimatedHoursNumeric.Value),
            CompletedDate = loadedAssignment.CompletedDate
        };
    }

    private Dictionary<string, string> ValidateFields(Assignment assignment)
    {
        var errors = AppServices.AssignmentService.GetValidationErrors(assignment, isNew: !assignmentId.HasValue);

        // Even zero can be a deliberate replacement, so require confirmation before saving.
        if (requiresHoursCorrection && !replaceHoursCheckBox.Checked)
        {
            errors[nameof(Assignment.EstimatedHours)] = "Check the box below to confirm the replacement hours.";
        }

        hasValidationErrors = errors.Count > 0;
        foreach (KeyValuePair<string, Control> field in validationFields)
        {
            errorProvider.SetError(field.Value, errors.GetValueOrDefault(field.Key, string.Empty));
        }

        return errors;
    }

    private void SaveButton_Click(object? sender, EventArgs e)
    {
        if (!isPrepared) return;

        try
        {
            Assignment assignment = ReadFields();
            var errors = ValidateFields(assignment);
            if (errors.Count > 0)
            {
                validationFields.First(field => errors.ContainsKey(field.Key)).Value.Focus();
                return;
            }

            if (assignmentId.HasValue)
                AppServices.AssignmentService.Update(assignment);
            else
                AppServices.AssignmentService.AddWithSubTasks(assignment, pendingSubTasks);

            DialogResult = DialogResult.OK;
            Close();
        }
        catch (Exception exception)
        {
            ShowError("We couldn't save the assignment.", exception, this);
        }
    }

    private void FormField_Changed(object? sender, EventArgs e)
    {
        if (isLoading || !isPrepared) return;
        if (sender == estimatedHoursNumeric && replaceHoursCheckBox.Checked)
        {
            // The previous confirmation only applied to the previous value.
            replaceHoursCheckBox.Checked = false;
            return;
        }
        if (!hasValidationErrors) return;

        try
        {
            ValidateFields(ReadFields());
        }
        catch (Exception exception)
        {
            ShowError("We couldn't validate the assignment.", exception, this);
        }
    }

    private void AddSubTaskButton_Click(object? sender, EventArgs e)
    {
        if (!isPrepared) return;

        try
        {
            string title = newSubTaskTextBox.Text.Trim();
            AppServices.AssignmentService.ValidateSubTaskTitle(title);
            SubTask subTask = new SubTask { Title = title, AssignmentId = loadedAssignment.Id };
            if (assignmentId.HasValue)
                subTask.Id = AppServices.AssignmentService.AddSubTask(subTask);
            else
                pendingSubTasks.Add(subTask);

            isLoading = true;
            subTasksCheckedListBox.Items.Add(subTask, false);
            newSubTaskTextBox.Clear();
            errorProvider.SetError(newSubTaskTextBox, string.Empty);
            newSubTaskTextBox.Focus();
        }
        catch (ValidationException exception)
        {
            errorProvider.SetError(newSubTaskTextBox, exception.Message);
            newSubTaskTextBox.Focus();
        }
        catch (Exception exception)
        {
            ShowError("We couldn't add the subtask.", exception, this);
        }
        finally
        {
            isLoading = false;
        }
    }

    private void SubTasksCheckedListBox_ItemCheck(object? sender, ItemCheckEventArgs e)
    {
        if (isLoading || !isPrepared || e.NewValue == e.CurrentValue) return;
        if (subTasksCheckedListBox.Items[e.Index] is not SubTask subTask) return;

        try
        {
            if (assignmentId.HasValue)
                AppServices.AssignmentService.ToggleSubTask(subTask.Id);

            subTask.IsDone = e.NewValue == CheckState.Checked;
        }
        catch (Exception exception)
        {
            // ItemCheck runs before the visual state changes; keep the old state if saving fails.
            e.NewValue = e.CurrentValue;
            ShowError("We couldn't update the subtask.", exception, this);
        }
    }

    private void RemoveSubTaskButton_Click(object? sender, EventArgs e)
    {
        if (subTasksCheckedListBox.SelectedItem is not SubTask subTask) return;

        try
        {
            if (assignmentId.HasValue)
                AppServices.AssignmentService.DeleteSubTask(subTask.Id);
            else
                pendingSubTasks.Remove(subTask);

            isLoading = true;
            subTasksCheckedListBox.Items.Remove(subTask);
            UpdateRemoveButton();
        }
        catch (Exception exception)
        {
            ShowError("We couldn't remove the subtask.", exception, this);
        }
        finally
        {
            isLoading = false;
        }
    }

    private void SubTasksCheckedListBox_SelectedIndexChanged(object? sender, EventArgs e)
    {
        UpdateRemoveButton();
    }

    private void UpdateRemoveButton()
    {
        removeSubTaskButton.Enabled = subTasksCheckedListBox.SelectedIndex >= 0;
    }

    private void NewSubTaskTextBox_TextChanged(object? sender, EventArgs e)
    {
        if (isLoading || !isPrepared || string.IsNullOrEmpty(errorProvider.GetError(newSubTaskTextBox))) return;

        try
        {
            AppServices.AssignmentService.ValidateSubTaskTitle(newSubTaskTextBox.Text);
            errorProvider.SetError(newSubTaskTextBox, string.Empty);
        }
        catch (ValidationException exception)
        {
            errorProvider.SetError(newSubTaskTextBox, exception.Message);
        }
        catch (Exception exception)
        {
            ShowError("We couldn't validate the subtask.", exception, this);
        }
    }

    private static void ShowError(string context, Exception exception, IWin32Window owner)
    {
        Debug.WriteLine(exception);
        // Keep service instructions visible, including the rare case of a partially saved assignment.
        MessageBox.Show(owner, context + "\n\n" + exception.Message, "StudyTrack",
            MessageBoxButtons.OK, MessageBoxIcon.Warning);
    }
}
