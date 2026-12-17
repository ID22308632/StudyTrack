using StudyTrack.Helpers;
using StudyTrack.Models;

namespace StudyTrack.Forms;

/// <summary>
/// Displays one course and the statistics supplied by the page's services.
/// </summary>
public partial class CourseCardControl : UserControl
{
    private bool isSelected;
    // Full, untruncated texts; the labels may show shortened versions ending in "…".
    private string courseCode = string.Empty;
    private string courseName = string.Empty;
    private string instructorText = string.Empty;
    private bool fitQueued;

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
    /// <param name="averageText">Ready-made text from GradeDisplay, such as "Grade average: 86%".</param>
    public void BindCourse(Course course, int assignmentCount, int completedCount, string averageText)
    {
        CourseId = course.Id;
        courseName = course.Name;
        instructorText = $"Instructor: {course.Instructor}";
        codeLabel.Text = $"Credits: {course.Credits}";
        assignmentCountLabel.Text = $"Assignments: {assignmentCount}  |  Completed: {completedCount}";
        averageLabel.Text = averageText;
        cardToolTip.SetToolTip(courseNameLabel, courseName);
        cardToolTip.SetToolTip(instructorLabel, instructorText);
        AccessibleName = course.Name;

        // A course without a code shows no badge rather than an empty dark box.
        courseCode = CourseDisplay.HasCode(course) ? course.Code.Trim() : string.Empty;
        courseCodeLabel.Visible = courseCode.Length > 0;
        cardToolTip.SetToolTip(courseCodeLabel, courseCode);
        // Show the full texts until the card knows its final size.
        courseCodeLabel.Text = courseCode;
        courseNameLabel.Text = courseName;
        instructorLabel.Text = instructorText;
        RequestFitText();

        colorBarPanel.BackColor = CourseDisplay.ParseColor(course.ColorHex);
    }

    // When a label is resized (window resize or DPI change), shorten its text again.
    private void FittedLabel_SizeChanged(object? sender, EventArgs e)
    {
        RequestFitText();
    }

    protected override void OnHandleCreated(EventArgs e)
    {
        base.OnHandleCreated(e);
        RequestFitText();
    }

    // Changing a label's text while the card is still being laid out makes the
    // layout give the label the wrong size. So the fitting is queued with
    // BeginInvoke and runs once the current layout has finished.
    private void RequestFitText()
    {
        if (fitQueued || !IsHandleCreated || IsDisposed) return;

        fitQueued = true;
        BeginInvoke(FitAllText);
    }

    private void FitAllText()
    {
        fitQueued = false;
        if (IsDisposed) return;

        FitLabel(courseCodeLabel, courseCode, LogicalToDeviceUnits(10));
        FitLabel(courseNameLabel, courseName, 0);
        FitLabel(instructorLabel, instructorText, 0);
    }

    // Shows fullText on one line, ending in "…" when it is too wide.
    // We shorten the text ourselves instead of using Label.AutoEllipsis, because
    // AutoEllipsis draws cut-off text higher than normal text, so cards with long
    // names would not line up with their neighbours.
    private static void FitLabel(Label label, string fullText, int extraPadding)
    {
        const TextFormatFlags flags = TextFormatFlags.SingleLine | TextFormatFlags.NoPrefix;
        int maxWidth = label.ClientSize.Width - label.Padding.Horizontal - extraPadding;
        label.Text = CourseDisplay.FitText(fullText, maxWidth,
            text => TextRenderer.MeasureText(text, label.Font, Size.Empty, flags).Width);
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
