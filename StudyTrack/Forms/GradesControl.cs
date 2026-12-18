using System.ComponentModel;
using System.Diagnostics;
using StudyTrack.Helpers;
using StudyTrack.Models;

namespace StudyTrack.Forms;

/// <summary>
/// Shows a course's grades and the estimates calculated by GradeService.
/// </summary>
public partial class GradesControl : UserControl
{
    // MainForm creates a fresh page on each visit. Remember only the course ID for this session.
    private static int? lastCourseId;
    private bool needsRefresh = true;

    public GradesControl()
    {
        InitializeComponent();
        ThemeManager.ThemeChanged += ThemeManager_ThemeChanged;
        Disposed += (_, _) => ThemeManager.ThemeChanged -= ThemeManager_ThemeChanged;
    }

    private bool IsInDesigner => DesignMode || LicenseManager.UsageMode == LicenseUsageMode.Designtime;

    private void GradesControl_Load(object? sender, EventArgs e)
    {
        if (!IsInDesigner && needsRefresh) RefreshPage();
    }

    private void GradesControl_VisibleChanged(object? sender, EventArgs e)
    {
        if (IsInDesigner) return;
        if (!Visible) needsRefresh = true;
        else if (IsHandleCreated && needsRefresh) RefreshPage();
    }

    private void RefreshPage()
    {
        needsRefresh = false;
        try
        {
            List<Course> courses = AppServices.CourseService.GetAll().OrderBy(course => course.Name).ToList();
            courseComboBox.DataSource = courses;
            courseComboBox.SelectedItem = courses.FirstOrDefault(course => course.Id == lastCourseId)
                ?? courses.FirstOrDefault();
            courseComboBox.Enabled = courses.Count > 0;
            gpaLabel.Text = GradeDisplay.FormatGpa(AppServices.GradeService.GetOverallGpa());
            LoadSelectedCourse();
        }
        catch (Exception exception)
        {
            courseComboBox.Enabled = false;
            gpaLabel.Text = "Estimated GPA " + GradeDisplay.NoValue;
            ShowPageMessage("Grades are unavailable. Please open this page again.");
            ShowError("We couldn't load your courses and grades. Please try again.", exception);
        }
    }

    private void CourseComboBox_SelectionChangeCommitted(object? sender, EventArgs e)
    {
        LoadSelectedCourse();
    }

    private void LoadSelectedCourse()
    {
        if (courseComboBox.SelectedItem is not Course course)
        {
            ShowPageMessage("Add a course on the Courses page to start entering grades.");
            return;
        }

        lastCourseId = course.Id;
        try
        {
            var service = AppServices.GradeService;
            List<GradeItem> grades = service.GetByCourse(course.Id);
            gradesGrid.Rows.Clear();
            foreach (GradeItem grade in grades)
            {
                int row = gradesGrid.Rows.Add(grade.Name, grade.ScoreObtained, grade.MaxScore,
                    service.GetPercentage(grade), grade.WeightPercent);
                gradesGrid.Rows[row].Tag = grade;
            }

            gradesGrid.ClearSelection();
            gradesGrid.CurrentCell = null;
            // "—" when grades exist but none has a positive weight yet, instead of 0%.
            var ring = GradeDisplay.GetAverageRing(grades.Count, service.GetWeightedAverageOrNull(course.Id));
            averageRing.CenterText = ring.Center;
            averageRing.Caption = ring.Caption;
            averageRing.Value = ring.Value;
            weightLabel.Text = $"{service.GetTotalWeight(grades):0.##}% of the course graded";
            ShowResult(string.Empty);
            messageLabel.Visible = false;
            gradesGrid.Visible = true;
            actionsPanel.Enabled = true;
            SetCalculatorEnabled(true);
        }
        catch (Exception exception)
        {
            ShowPageMessage("Grades are unavailable for this course.");
            ShowError("We couldn't load these grades. Please try again.", exception);
        }
    }

    private void ShowPageMessage(string message)
    {
        gradesGrid.Rows.Clear();
        gradesGrid.Visible = false;
        messageLabel.Text = message;
        messageLabel.Visible = true;
        actionsPanel.Enabled = false;
        SetCalculatorEnabled(false);
        averageRing.CenterText = GradeDisplay.NoValue;
        averageRing.Caption = string.Empty;
        averageRing.Value = 0;
        weightLabel.Text = string.Empty;
        ShowResult(string.Empty);
    }

    private void SetCalculatorEnabled(bool enabled)
    {
        // Disabling the whole panel makes WinForms draw the captions too dark to read.
        finalWeightNumeric.Enabled = enabled;
        targetNumeric.Enabled = enabled;
        calculateButton.Enabled = enabled;
    }

    private GradeItem? GetSelectedGrade()
    {
        if (gradesGrid.SelectedRows.Count > 0)
        {
            return gradesGrid.SelectedRows[0].Tag as GradeItem;
        }

        MessageBox.Show(this, "Please select a grade from the list first.", "StudyTrack",
            MessageBoxButtons.OK, MessageBoxIcon.Information);
        return null;
    }

    private void AddButton_Click(object? sender, EventArgs e)
    {
        OpenGradeDialog(null);
    }

    private void EditButton_Click(object? sender, EventArgs e)
    {
        GradeItem? grade = GetSelectedGrade();
        if (grade != null) OpenGradeDialog(grade);
    }

    private void OpenGradeDialog(GradeItem? grade)
    {
        if (courseComboBox.SelectedItem is not Course course) return;
        try
        {
            using GradeEditForm dialog = new GradeEditForm(course.Id, grade);
            if (dialog.ShowDialog(this) == DialogResult.OK) RefreshPage();
        }
        catch (Exception exception)
        {
            ShowError("We couldn't open the grade editor. Please try again.", exception);
        }
    }

    private void DeleteButton_Click(object? sender, EventArgs e)
    {
        GradeItem? grade = GetSelectedGrade();
        if (grade is null) return;

        DialogResult answer = MessageBox.Show(this, $"Are you sure?\n\nThis will delete the grade “{grade.Name}”.",
            "Delete grade", MessageBoxButtons.YesNo, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2);
        if (answer != DialogResult.Yes) return;

        try
        {
            AppServices.GradeService.Delete(grade.Id);
            RefreshPage();
        }
        catch (Exception exception)
        {
            ShowError("We couldn't delete the grade. Please try again.", exception);
        }
    }

    private void CalculatorInput_ValueChanged(object? sender, EventArgs e)
    {
        ShowResult(string.Empty);
    }

    /// <summary>
    /// Shows the calculator's answer on a soft teal background, or hides it when empty.
    /// </summary>
    private void ShowResult(string text)
    {
        resultLabel.Text = text;
        ThemePalette palette = ThemeManager.Current;
        resultLabel.BackColor = text.Length == 0
            ? palette.PanelBack
            : palette.GetToneBackground(Tone.Accent, palette.PanelBack);
    }

    private void ThemeManager_ThemeChanged(object? sender, EventArgs e)
    {
        if (!IsDisposed) ShowResult(resultLabel.Text);
    }

    private void CalculateButton_Click(object? sender, EventArgs e)
    {
        if (courseComboBox.SelectedItem is not Course course) return;
        ShowResult(string.Empty);
        try
        {
            double needed = AppServices.GradeService.GetNeededOnFinal(course.Id,
                (double)finalWeightNumeric.Value, (double)targetNumeric.Value);
            ShowResult(needed switch
            {
                > 100 => "Not reachable with the final alone",
                <= 0 => "You have already reached your target",
                _ => $"You need {needed:0.##}% on the final"
            });
        }
        catch (Exception exception)
        {
            ShowError("We couldn't calculate the final exam grade. Please try again.", exception);
        }
    }

    private void ShowError(string message, Exception exception)
    {
        Debug.WriteLine(exception);
        MessageBox.Show(this, exception is ValidationException ? exception.Message : message,
            "StudyTrack", MessageBoxButtons.OK, MessageBoxIcon.Warning);
    }
}
