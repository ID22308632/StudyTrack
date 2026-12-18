using System.ComponentModel;
using System.Diagnostics;
using StudyTrack.Helpers;
using StudyTrack.Models;

namespace StudyTrack.Forms;

/// <summary>
/// Displays selectable course cards using data supplied by the shared services.
/// </summary>
public partial class CoursesControl : UserControl
{
    private int? selectedCourseId;
    private bool isLoaded;
    private bool refreshWhenShown;

    public CoursesControl()
    {
        InitializeComponent();
    }

    private bool IsInDesigner => DesignMode || LicenseManager.UsageMode == LicenseUsageMode.Designtime;

    private void CoursesControl_Load(object? sender, EventArgs e)
    {
        if (IsInDesigner) return;

        isLoaded = true;
        refreshWhenShown = false;
        RefreshCourses();
    }

    private void CoursesControl_VisibleChanged(object? sender, EventArgs e)
    {
        if (IsInDesigner) return;

        if (!Visible)
        {
            refreshWhenShown = isLoaded;
        }
        else if (isLoaded && refreshWhenShown)
        {
            refreshWhenShown = false;
            RefreshCourses();
        }
    }

    private void RefreshCourses()
    {
        coursesFlowPanel.SuspendLayout();

        try
        {
            List<Course> courses = AppServices.CourseService.GetAll();
            Dictionary<int, int> assignmentCounts = AppServices.StatsService.GetTasksPerCourse();
            Dictionary<int, int> completedCounts = AppServices.StatsService.GetCompletedTasksPerCourse();

            if (!courses.Any(course => course.Id == selectedCourseId))
            {
                selectedCourseId = null;
            }

            ClearCards();
            hintLabel.Text = courses.Count == 0
                ? "No courses yet. Use Add course to create your first one."
                : "Click a course to select it. Double-click to edit it.";
            foreach (Course course in courses.OrderBy(course => course.Name))
            {
                int gradeCount = AppServices.GradeService.GetByCourse(course.Id).Count;
                double? average = AppServices.GradeService.GetWeightedAverageOrNull(course.Id);
                CourseCardControl card = new CourseCardControl();
                card.BindCourse(course, assignmentCounts.GetValueOrDefault(course.Id),
                    completedCounts.GetValueOrDefault(course.Id), GradeDisplay.FormatCardAverage(gradeCount, average));
                card.IsSelected = course.Id == selectedCourseId;
                card.Click += CourseCard_Click;
                card.DoubleClick += CourseCard_DoubleClick;
                coursesFlowPanel.Controls.Add(card);
            }
        }
        catch (Exception exception)
        {
            ClearCards();
            ShowError("We couldn't load your courses. Please try opening this page again.", exception);
        }
        finally
        {
            SizeCards();
            coursesFlowPanel.ResumeLayout();
        }
    }

    private void CoursesFlowPanel_Resize(object? sender, EventArgs e)
    {
        SizeCards();
    }

    // Stretch the cards so as many columns as possible fit the current width.
    private void SizeCards()
    {
        List<CourseCardControl> cards = coursesFlowPanel.Controls.OfType<CourseCardControl>().ToList();
        if (cards.Count == 0) return;

        // Always leave room for the scroll bar, so its appearing cannot change the column count.
        int available = coursesFlowPanel.ClientSize.Width - coursesFlowPanel.Padding.Horizontal
            - (coursesFlowPanel.VerticalScroll.Visible ? 0 : SystemInformation.VerticalScrollBarWidth);
        int width = CourseDisplay.GetCardWidth(available, cards[0].MinimumSize.Width, cards[0].Margin.Horizontal);

        coursesFlowPanel.SuspendLayout();
        foreach (CourseCardControl card in cards)
        {
            card.Width = width;
        }
        coursesFlowPanel.ResumeLayout();
    }

    private void ClearCards()
    {
        // Removing a control alone does not dispose it. Release old cards on every refresh.
        while (coursesFlowPanel.Controls.Count > 0)
        {
            Control card = coursesFlowPanel.Controls[0];
            coursesFlowPanel.Controls.Remove(card);
            card.Dispose();
        }
    }

    private void SelectCourse(int courseId)
    {
        selectedCourseId = courseId;
        foreach (CourseCardControl card in coursesFlowPanel.Controls.OfType<CourseCardControl>())
        {
            card.IsSelected = card.CourseId == courseId;
        }
    }

    private void CourseCard_Click(object? sender, EventArgs e)
    {
        if (sender is CourseCardControl card)
        {
            SelectCourse(card.CourseId);
        }
    }

    private void CourseCard_DoubleClick(object? sender, EventArgs e)
    {
        if (sender is CourseCardControl card)
        {
            SelectCourse(card.CourseId);
            OpenCourseDialog(card.CourseId);
        }
    }

    private void AddButton_Click(object? sender, EventArgs e)
    {
        OpenCourseDialog(null);
    }

    private void EditButton_Click(object? sender, EventArgs e)
    {
        if (!selectedCourseId.HasValue)
        {
            ShowInformation("Please select a course to edit.");
            return;
        }

        OpenCourseDialog(selectedCourseId.Value);
    }

    private void OpenCourseDialog(int? courseId)
    {
        try
        {
            using CourseEditForm dialog = new CourseEditForm(courseId);
            if (!dialog.LoadForDisplay(this)) return;

            if (dialog.ShowDialog(this) == DialogResult.OK)
            {
                RefreshCourses();
            }
        }
        catch (Exception exception)
        {
            ShowError("We couldn't open the course editor. Please try again.", exception);
        }
    }

    private void DeleteButton_Click(object? sender, EventArgs e)
    {
        if (!selectedCourseId.HasValue)
        {
            ShowInformation("Please select a course to delete.");
            return;
        }

        DialogResult answer = MessageBox.Show(this,
            "Are you sure?\n\nAll assignments, grades and study sessions for this course will also be deleted.",
            "Delete course", MessageBoxButtons.YesNo, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2);
        if (answer != DialogResult.Yes) return;

        try
        {
            AppServices.CourseService.Delete(selectedCourseId.Value);
            selectedCourseId = null;
            RefreshCourses();
        }
        catch (Exception exception)
        {
            ShowError("We couldn't delete the course. Please try again.", exception);
        }
    }

    private void ShowInformation(string message)
    {
        MessageBox.Show(this, message, "StudyTrack", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    private void ShowError(string message, Exception exception)
    {
        Debug.WriteLine(exception);
        string friendlyMessage = exception is ValidationException ? exception.Message : message;
        MessageBox.Show(this, friendlyMessage, "StudyTrack", MessageBoxButtons.OK, MessageBoxIcon.Warning);
    }
}
