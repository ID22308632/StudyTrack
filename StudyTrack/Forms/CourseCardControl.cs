using System.Drawing.Drawing2D;
using StudyTrack.Helpers;
using StudyTrack.Models;

namespace StudyTrack.Forms;

/// <summary>
/// Displays one course and the statistics supplied by the page's services.
/// The card is drawn with rounded corners and a thin strip in the course colour.
/// </summary>
public partial class CourseCardControl : UserControl
{
    private bool isSelected;
    private Color courseColor = Color.Gray;
    // Full, untruncated texts; the labels may show shortened versions ending in "…".
    private string courseName = string.Empty;
    private string instructorText = string.Empty;
    private bool fitQueued;

    public CourseCardControl()
    {
        InitializeComponent();
        SetStyle(ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw |
            ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint, true);
        // Cards can be created after the Courses page has already been themed.
        ThemeManager.Apply(this);
    }

    internal void ApplyTheme(ThemePalette palette)
    {
        BackColor = palette.PanelBack;
        cardLayout.BackColor = palette.PanelBack;
        courseNameLabel.ForeColor = palette.Text;
        creditsLabel.ForeColor = palette.MutedText;
        instructorLabel.ForeColor = palette.MutedText;
        assignmentCountLabel.ForeColor = palette.MutedText;
        averageLabel.ForeColor = palette.AccentOnPanel;
        // The drawn parts read the theme when they paint; they only need the card colour.
        codePill.BackColor = palette.PanelBack;
        progressLine.BackColor = palette.PanelBack;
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
        courseColor = CourseDisplay.ParseColor(course.ColorHex);
        instructorText = CourseDisplay.FormatInstructor(course.Instructor);
        creditsLabel.Text = CourseDisplay.FormatCredits(course.Credits);
        assignmentCountLabel.Text = CourseDisplay.FormatAssignmentProgress(completedCount, assignmentCount);
        progressLine.Value = CourseDisplay.GetCompletionPercent(completedCount, assignmentCount);
        progressLine.BarColor = courseColor;
        averageLabel.Text = averageText;
        cardToolTip.SetToolTip(courseNameLabel, courseName);
        cardToolTip.SetToolTip(instructorLabel, instructorText);
        AccessibleName = course.Name;

        // A course without a code shows no badge rather than an empty one.
        string code = CourseDisplay.HasCode(course) ? course.Code.Trim() : string.Empty;
        codePill.Text = code;
        codePill.PillColor = courseColor;
        codePill.Visible = code.Length > 0;
        cardToolTip.SetToolTip(codePill, code);

        // Show the full texts until the card knows its final size.
        courseNameLabel.Text = courseName;
        instructorLabel.Text = instructorText;
        RequestFitText();
        Invalidate();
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

        // The code badge is as wide as its text needs, but never wider than its column.
        if (codePill.Visible)
            codePill.Width = Math.Min(codePill.GetPreferredWidth(), Math.Max(LogicalToDeviceUnits(40), cardLayout.GetColumnWidths()[0]));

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

    // Draws the rounded card, the course-colour strip along the top and the border.
    // A selected card gets a thicker teal border.
    protected override void OnPaintBackground(PaintEventArgs e)
    {
        Graphics graphics = e.Graphics;
        graphics.Clear(Parent?.BackColor ?? BackColor);
        if (Width < 8 || Height < 8) return;

        ThemePalette palette = ThemeManager.Current;
        graphics.SmoothingMode = SmoothingMode.AntiAlias;
        float borderWidth = isSelected ? LogicalToDeviceUnits(2) : 1;
        float inset = borderWidth / 2;
        RectangleF bounds = new RectangleF(inset, inset, Width - 1 - inset * 2, Height - 1 - inset * 2);
        using GraphicsPath shape = CardPanel.CreateRoundedRectangle(bounds, LogicalToDeviceUnits(10));
        using (SolidBrush fill = new SolidBrush(BackColor))
            graphics.FillPath(fill, shape);

        GraphicsState state = graphics.Save();
        graphics.SetClip(shape);
        using (SolidBrush strip = new SolidBrush(courseColor))
            graphics.FillRectangle(strip, 0, 0, Width, LogicalToDeviceUnits(6));
        graphics.Restore(state);

        using Pen border = new Pen(isSelected ? palette.AccentOnPanel : palette.Border, borderWidth);
        graphics.DrawPath(border, shape);
    }

    protected override void OnParentBackColorChanged(EventArgs e)
    {
        base.OnParentBackColorChanged(e);
        Invalidate();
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
