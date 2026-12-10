namespace StudyTrack.Forms;

/// <summary>
/// Hosts sidebar navigation and the currently selected section.
/// </summary>
public partial class MainForm : Form
{
    public MainForm()
    {
        InitializeComponent();
        ShowSection(new DashboardControl(), dashboardButton);
    }

    private void ShowSection(UserControl page, Button activeButton)
    {
        contentPanel.SuspendLayout();

        // Dispose the previous page so repeated navigation releases its resources.
        while (contentPanel.Controls.Count > 0)
        {
            Control previousPage = contentPanel.Controls[0];
            contentPanel.Controls.Remove(previousPage);
            previousPage.Dispose();
        }

        page.Dock = DockStyle.Fill;
        contentPanel.Controls.Add(page);
        contentPanel.ResumeLayout();

        foreach (Control control in sidebarPanel.Controls)
        {
            if (control is Button button)
            {
                bool isActive = button == activeButton;
                button.BackColor = isActive ? Color.FromArgb(139, 30, 63) : sidebarPanel.BackColor;
                button.ForeColor = isActive ? Color.White : Color.FromArgb(230, 230, 235);
                button.FlatAppearance.MouseOverBackColor = isActive
                    ? Color.FromArgb(155, 40, 73)
                    : Color.FromArgb(48, 48, 58);
                button.FlatAppearance.MouseDownBackColor = isActive
                    ? Color.FromArgb(116, 24, 52)
                    : Color.FromArgb(58, 58, 69);
            }
        }
    }

    private void DashboardButton_Click(object? sender, EventArgs e)
    {
        ShowSection(new DashboardControl(), dashboardButton);
    }

    private void AssignmentsButton_Click(object? sender, EventArgs e)
    {
        ShowSection(new AssignmentsControl(), assignmentsButton);
    }

    private void CalendarButton_Click(object? sender, EventArgs e)
    {
        ShowSection(new CalendarControl(), calendarButton);
    }

    private void CoursesButton_Click(object? sender, EventArgs e)
    {
        ShowSection(new CoursesControl(), coursesButton);
    }

    private void GradesButton_Click(object? sender, EventArgs e)
    {
        ShowSection(new GradesControl(), gradesButton);
    }

    private void StudyTimerButton_Click(object? sender, EventArgs e)
    {
        ShowSection(new StudyTimerControl(), studyTimerButton);
    }

    private void SettingsButton_Click(object? sender, EventArgs e)
    {
        ShowSection(new SettingsControl(), settingsButton);
    }
}
