using System.Diagnostics;
using System.Globalization;
using StudyTrack.Helpers;
using StudyTrack.Models;

namespace StudyTrack.Forms;

/// <summary>
/// Adds or edits one grade for the selected course.
/// </summary>
public partial class GradeEditForm : Form
{
    private readonly int courseId;
    private readonly int? gradeId;
    private readonly Dictionary<string, Control> validationFields;
    private bool hasValidationErrors;

    public GradeEditForm()
    {
        InitializeComponent();
        validationFields = new Dictionary<string, Control>
        {
            [nameof(GradeItem.Name)] = nameTextBox,
            [nameof(GradeItem.ScoreObtained)] = scoreTextBox,
            [nameof(GradeItem.MaxScore)] = maxScoreTextBox,
            [nameof(GradeItem.WeightPercent)] = weightTextBox
        };
        ThemeManager.Apply(this);
    }

    public GradeEditForm(int courseId, GradeItem? existing = null) : this()
    {
        this.courseId = courseId;
        if (existing is null) return;

        gradeId = existing.Id;
        Text = "Edit Grade";
        nameTextBox.Text = existing.Name;
        scoreTextBox.Text = existing.ScoreObtained.ToString();
        maxScoreTextBox.Text = existing.MaxScore.ToString();
        weightTextBox.Text = existing.WeightPercent.ToString();
    }

    private static double ReadNumber(TextBox field)
    {
        // Let GradeService report invalid input instead of treating it as a zero score.
        return double.TryParse(field.Text, NumberStyles.Float, CultureInfo.CurrentCulture, out double value)
            ? value : double.NaN;
    }

    private GradeItem ReadFields()
    {
        // Keep the original grade unchanged if the user cancels.
        return new GradeItem
        {
            Id = gradeId.GetValueOrDefault(),
            CourseId = courseId,
            Name = nameTextBox.Text.Trim(),
            ScoreObtained = ReadNumber(scoreTextBox),
            MaxScore = ReadNumber(maxScoreTextBox),
            WeightPercent = ReadNumber(weightTextBox)
        };
    }

    private void ShowFieldErrors(GradeItem grade, bool focusFirst)
    {
        Dictionary<string, string> errors = AppServices.GradeService.GetValidationErrors(grade);
        hasValidationErrors = errors.Count > 0;
        foreach (KeyValuePair<string, Control> field in validationFields)
        {
            errorProvider.SetError(field.Value, errors.GetValueOrDefault(field.Key, string.Empty));
            if (focusFirst && errors.ContainsKey(field.Key))
            {
                field.Value.Focus();
                focusFirst = false;
            }
        }
    }

    private void FormField_Changed(object? sender, EventArgs e)
    {
        if (!hasValidationErrors) return;

        try
        {
            ShowFieldErrors(ReadFields(), focusFirst: false);
        }
        catch (Exception exception)
        {
            ShowError("We couldn't check the grade. Please try again.", exception);
        }
    }

    private void SaveButton_Click(object? sender, EventArgs e)
    {
        try
        {
            GradeItem grade = ReadFields();
            ShowFieldErrors(grade, focusFirst: true);
            if (hasValidationErrors) return;

            if (gradeId.HasValue)
                AppServices.GradeService.Update(grade);
            else
                AppServices.GradeService.Add(grade);

            DialogResult = DialogResult.OK;
        }
        catch (Exception exception)
        {
            ShowError("We couldn't save the grade. Please try again.", exception);
        }
    }

    private void ShowError(string message, Exception exception)
    {
        Debug.WriteLine(exception);
        MessageBox.Show(this, exception is ValidationException ? exception.Message : message,
            "StudyTrack", MessageBoxButtons.OK, MessageBoxIcon.Warning);
    }
}
