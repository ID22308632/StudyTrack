using System.Diagnostics;
using StudyTrack.Helpers;
using StudyTrack.Models;

namespace StudyTrack.Forms;

/// <summary>
/// Collects course details and delegates validation and saving to CourseService.
/// </summary>
public partial class CourseEditForm : Form
{
    private readonly int? courseId;
    private readonly Dictionary<string, Control> validationFields;
    private Course loadedCourse = new Course();
    private string selectedColorHex = "#8B1E3F";
    private bool isLoading;
    private bool isPrepared;
    private bool hasValidationErrors;

    public CourseEditForm()
    {
        InitializeComponent();
        validationFields = new Dictionary<string, Control>
        {
            [nameof(Course.Name)] = nameTextBox,
            [nameof(Course.Credits)] = creditsNumeric,
            [nameof(Course.ColorHex)] = colorButton
        };
        ThemeManager.Apply(this);
    }

    public CourseEditForm(int? courseId) : this()
    {
        this.courseId = courseId;
    }

    /// <summary>
    /// Prepares the dialog before ShowDialog and reports a missing course gracefully.
    /// </summary>
    public bool LoadForDisplay(IWin32Window owner)
    {
        try
        {
            isLoading = true;
            Course? course = courseId.HasValue
                ? AppServices.CourseService.GetById(courseId.Value)
                : new Course { ColorHex = "#8B1E3F" };
            if (course is null)
            {
                MessageBox.Show(owner, "This course no longer exists.", "StudyTrack",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return false;
            }

            loadedCourse = course;
            Text = courseId.HasValue ? "Edit Course" : "Add Course";
            nameTextBox.Text = course.Name;
            codeTextBox.Text = course.Code;
            instructorTextBox.Text = course.Instructor;
            creditsNumeric.Value = course.Credits;
            selectedColorHex = course.ColorHex;
            UpdateColorButton();
            errorProvider.Clear();
            hasValidationErrors = false;
            isPrepared = true;
            return true;
        }
        catch (Exception exception)
        {
            ShowError("We couldn't open the course.", exception, owner);
            return false;
        }
        finally
        {
            isLoading = false;
        }
    }

    private Course ReadFields()
    {
        // A fresh model keeps Cancel from changing the loaded course.
        return new Course
        {
            Id = loadedCourse.Id,
            Name = nameTextBox.Text.Trim(),
            Code = codeTextBox.Text.Trim(),
            Instructor = instructorTextBox.Text.Trim(),
            Credits = decimal.ToInt32(creditsNumeric.Value),
            ColorHex = selectedColorHex
        };
    }

    private void ApplyValidationErrors(Dictionary<string, string> errors)
    {
        hasValidationErrors = errors.Count > 0;
        foreach (KeyValuePair<string, Control> field in validationFields)
        {
            errorProvider.SetError(field.Value, errors.GetValueOrDefault(field.Key, string.Empty));
        }
    }

    private void SaveButton_Click(object? sender, EventArgs e)
    {
        if (!isPrepared) return;

        try
        {
            Course course = ReadFields();
            Dictionary<string, string> errors = AppServices.CourseService.GetValidationErrors(course);
            ApplyValidationErrors(errors);
            if (errors.Count > 0)
            {
                validationFields.FirstOrDefault(field => errors.ContainsKey(field.Key)).Value?.Focus();
                return;
            }

            if (courseId.HasValue)
                AppServices.CourseService.Update(course);
            else
                AppServices.CourseService.Add(course);

            DialogResult = DialogResult.OK;
            Close();
        }
        catch (Exception exception)
        {
            ShowError("We couldn't save the course.", exception, this);
        }
    }

    private void FormField_Changed(object? sender, EventArgs e)
    {
        if (isLoading || !isPrepared || !hasValidationErrors) return;

        try
        {
            ApplyValidationErrors(AppServices.CourseService.GetValidationErrors(ReadFields()));
        }
        catch (Exception exception)
        {
            ShowError("We couldn't validate the course.", exception, this);
        }
    }

    private void ColorButton_Click(object? sender, EventArgs e)
    {
        try
        {
            colorDialog.Color = colorButton.BackColor;
            if (colorDialog.ShowDialog(this) != DialogResult.OK) return;

            Color color = colorDialog.Color;
            // Store the selected RGB value consistently, including named system colors.
            selectedColorHex = $"#{color.R:X2}{color.G:X2}{color.B:X2}";
            UpdateColorButton();
            FormField_Changed(sender, e);
        }
        catch (Exception exception)
        {
            ShowError("We couldn't select a color.", exception, this);
        }
    }

    private void UpdateColorButton()
    {
        Color color;
        try
        {
            color = ColorTranslator.FromHtml(selectedColorHex);
        }
        catch (Exception exception)
        {
            Debug.WriteLine(exception);
            color = Color.FromArgb(139, 30, 63);
        }

        colorButton.Text = selectedColorHex;
        colorButton.BackColor = color;
        colorButton.ForeColor = color.GetBrightness() > 0.6F ? Color.Black : Color.White;
    }

    private static void ShowError(string context, Exception exception, IWin32Window owner)
    {
        Debug.WriteLine(exception);
        MessageBox.Show(owner, context + "\n\n" + exception.Message, "StudyTrack",
            MessageBoxButtons.OK, MessageBoxIcon.Warning);
    }
}
