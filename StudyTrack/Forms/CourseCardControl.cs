using System.Diagnostics;
using StudyTrack.Helpers;
using StudyTrack.Models;

namespace StudyTrack.Forms;

/// <summary>
/// Displays one course and the statistics supplied by the page's services.
/// </summary>
public partial class CourseCardControl : UserControl
{
    private bool isSelected;

    public CourseCardControl()
    {
        InitializeComponent();
        DoubleBuffered = true;
        // Cards can be created after the Courses page has already been themed.
        ThemeManager.Apply(this);
    }

    internal void ApplyTheme(ThemePalette palette)
    {
        BackColor = palette.PanelBack;
        cardLayout.BackColor = palette.PanelBack;
        courseNameLabel.ForeColor = palette.Text;
        Color details = palette == ThemePalette.Dark ? palette.DrawingMutedText : Color.FromArgb(54, 54, 63);
        courseCodeLabel.BackColor = CourseAccent.BadgeBack;
        codeLabel.ForeColor = details;
        instructorLabel.ForeColor = details;
        assignmentCountLabel.ForeColor = details;
        averageLabel.ForeColor = palette.AccentOnPanel;
        Invalidate(true);
    }

    public int CourseId { get; private set; }

    public bool IsSelected
    {
        get => isSelected;
        set
        {
            isSelected = value;
            Invalidate();
        }
    }

    /// <summary>
    /// Formats data for display; counts and averages are calculated by services.
    /// </summary>
    public void BindCourse(Course course, int assignmentCount, int completedCount, double? currentAverage)
    {
        CourseId = course.Id;
        courseNameLabel.Text = course.Name;
        courseCodeLabel.Text = course.Code;
        codeLabel.Text = $"Credits: {course.Credits}";
        instructorLabel.Text = $"Instructor: {course.Instructor}";
        assignmentCountLabel.Text = $"Assignments: {assignmentCount}  |  Completed: {completedCount}";
        averageLabel.Text = currentAverage.HasValue
            ? $"Grade average: {currentAverage.Value:0.#}%"
            : "No grades yet";
        cardToolTip.SetToolTip(courseNameLabel, course.Name);
        cardToolTip.SetToolTip(courseCodeLabel, course.Code);
        cardToolTip.SetToolTip(instructorLabel, instructorLabel.Text);
        AccessibleName = course.Name;

        try
        {
            colorBarPanel.BackColor = ColorTranslator.FromHtml(course.ColorHex);
        }
        catch (Exception exception)
        {
            // An invalid display color should not prevent the course from appearing.
            Debug.WriteLine(exception);
            colorBarPanel.BackColor = Color.Gray;
        }
    }

    private void ColorBarPanel_Paint(object? sender, PaintEventArgs e)
    {
        CourseAccent.DrawStripes(e.Graphics, colorBarPanel.ClientRectangle, stripeCount: 3);
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        if (Width < 3 || Height < 3) return;

        ThemePalette palette = ThemeManager.Current;
        Color normalBorder = palette == ThemePalette.Dark ? palette.DrawingLine : Color.FromArgb(220, 220, 227);
        Color borderColor = isSelected ? palette.AccentOnPanel : normalBorder;
        using Pen border = new Pen(borderColor, isSelected ? 2F : 1F);
        e.Graphics.DrawRectangle(border, new Rectangle(1, 1, Width - 3, Height - 3));
    }

    // Forward clicks from every child so the whole card acts as one selectable item.
    private void CardPart_Click(object? sender, EventArgs e)
    {
        OnClick(e);
    }

    private void CardPart_DoubleClick(object? sender, EventArgs e)
    {
        OnDoubleClick(e);
    }
}
