using System.Diagnostics;
using StudyTrack.Helpers;
using StudyTrack.Models;

namespace StudyTrack.Forms;

/// <summary>
/// Hosts sidebar navigation and the currently selected section.
/// </summary>
public partial class MainForm : Form
{
    private const int MaxIndividualReminders = 3;
    private FormWindowState restoreState = FormWindowState.Normal;
    private bool showingReminders;
    private StudyTimerControl? studyTimerPage;

    public MainForm()
    {
        InitializeComponent();
        ShowDashboard();
        ThemeManager.Apply(this);
        ThemeManager.ThemeChanged += ThemeChanged;
        Disposed += (_, _) => ThemeManager.ThemeChanged -= ThemeChanged;
    }

    private void ThemeChanged(object? sender, EventArgs e)
    {
        // The current page and the hidden timer are both children of this window.
        ThemeManager.Apply(this);
    }

    private static void Page_VisibleChanged(object? sender, EventArgs e)
    {
        if (sender is UserControl page && page.Visible) ThemeManager.Apply(page);
    }

    private void MainForm_Shown(object? sender, EventArgs e)
    {
        trayIcon.Icon = SystemIcons.Application;
        trayIcon.Visible = true;
        reminderTimer.Start();
    }

    private void MainForm_Resize(object? sender, EventArgs e)
    {
        if (WindowState == FormWindowState.Minimized)
        {
            Hide();
            ShowInTaskbar = false;
        }
        else
        {
            restoreState = WindowState;
        }
    }

    private void RestoreWindow()
    {
        ShowInTaskbar = true;
        if (WindowState == FormWindowState.Minimized) WindowState = restoreState;
        Show();
        BringToFront();
        Activate();
    }

    private void OpenStudyTrack_Click(object? sender, EventArgs e)
    {
        RestoreWindow();
    }

    private void ExitMenuItem_Click(object? sender, EventArgs e)
    {
        Close();
    }

    private void MainForm_FormClosed(object? sender, FormClosedEventArgs e)
    {
        // Remove the icon immediately. The designer's components container disposes both.
        reminderTimer.Stop();
        trayIcon.Visible = false;
    }

    private void TrayIcon_BalloonTipClicked(object? sender, EventArgs e)
    {
        RestoreWindow();
        ShowSection(new AssignmentsControl(), assignmentsButton);
    }

    private async void ReminderTimer_Tick(object? sender, EventArgs e)
    {
        // The first check runs after five seconds, then every 15 seconds so that a
        // "due now" alert appears close to the actual due time.
        reminderTimer.Interval = 15_000;
        if (showingReminders) return;

        try
        {
            showingReminders = true;

            // Deadlines arriving right now come first, then the early "coming up" reminders.
            int dueNowShown = await ShowDueNowAlertsAsync();
            if (dueNowShown > 0)
            {
                // Give the last "due now" balloon time to be seen before the next one replaces it.
                await Task.Delay(6000);
                if (IsDisposed || Disposing) return;
            }

            await ShowUpcomingRemindersAsync();
        }
        catch (Exception exception)
        {
            Debug.WriteLine(exception);
        }
        finally
        {
            showingReminders = false;
        }
    }

    /// <summary>
    /// Shows a "Due now" balloon for each assignment whose due time has just arrived.
    /// Returns how many balloons were shown.
    /// </summary>
    private async Task<int> ShowDueNowAlertsAsync()
    {
        var reminders = AppServices.ReminderService;
        List<Assignment> pending = reminders.GetDueNowAlerts(DateTime.Now);
        int displayed = 0;
        while (pending.Count > 0 && displayed < MaxIndividualReminders)
        {
            Assignment assignment = pending[0];
            Course? course = AppServices.CourseService.GetById(assignment.CourseId);
            string courseName = course?.Name ?? "Unknown course";
            trayIcon.ShowBalloonTip(5000, $"Due now: {assignment.Title}",
                $"{courseName}\nDue at {assignment.DueDate:t}", ToolTipIcon.Warning);
            reminders.MarkDueAlerted(assignment.Id, assignment.DueDate);
            displayed++;
            pending.RemoveAt(0);
            if (pending.Count == 0) return displayed;

            // Space the balloons apart and drop items that changed in the meantime.
            await Task.Delay(6000);
            if (IsDisposed || Disposing) return displayed;
            pending = reminders.RevalidateQueuedDueAlerts(pending, DateTime.Now);
        }

        if (pending.Count > 0)
        {
            string summary = pending.Count == 1
                ? "and 1 more assignment is due now"
                : $"and {pending.Count} more assignments are due now";
            trayIcon.ShowBalloonTip(5000, "StudyTrack", summary, ToolTipIcon.Warning);
            displayed++;
            foreach (Assignment remaining in pending)
            {
                reminders.MarkDueAlerted(remaining.Id, remaining.DueDate);
            }
        }

        return displayed;
    }

    /// <summary>
    /// Shows the early reminders for deadlines inside the reminder window from Settings.
    /// </summary>
    private async Task ShowUpcomingRemindersAsync()
    {
        var reminders = AppServices.ReminderService;
        List<Assignment> pending = reminders.GetPendingReminders(DateTime.Now);
        int displayed = 0;
        while (pending.Count > 0 && displayed < MaxIndividualReminders)
        {
            Assignment assignment = pending[0];
            Course? course = AppServices.CourseService.GetById(assignment.CourseId);
            string courseName = course?.Name ?? "Unknown course";
            trayIcon.ShowBalloonTip(5000, assignment.Title,
                $"{courseName}\nDue {assignment.DueDate:g}", ToolTipIcon.Info);
            reminders.MarkReminded(assignment.Id, assignment.DueDate);
            displayed++;
            pending.RemoveAt(0);
            if (pending.Count == 0) return;

            // Space display requests apart, then refresh the queue before the next
            // individual balloon or the summary. Skipped items use no extra delay.
            await Task.Delay(6000);
            if (IsDisposed || Disposing) return;
            pending = reminders.RevalidateQueuedReminders(pending, DateTime.Now);
        }

        if (pending.Count > 0)
        {
            string summary = pending.Count == 1
                ? "and 1 more deadline coming up"
                : $"and {pending.Count} more deadlines coming up";
            trayIcon.ShowBalloonTip(5000, "StudyTrack", summary, ToolTipIcon.Info);
            foreach (Assignment remaining in pending)
            {
                reminders.MarkReminded(remaining.Id, remaining.DueDate);
            }
        }
    }

    private void Settings_TestNotificationRequested(object? sender, EventArgs e)
    {
        try
        {
            trayIcon.ShowBalloonTip(5000, "StudyTrack", "This is a test notification.", ToolTipIcon.Info);
        }
        catch (Exception exception)
        {
            Debug.WriteLine(exception);
        }
    }

    private void ShowSection(UserControl page, Button activeButton)
    {
        contentPanel.SuspendLayout();

        // Keep the timer attached so it can finish in the background and is disposed with the form.
        for (int i = contentPanel.Controls.Count - 1; i >= 0; i--)
        {
            Control previousPage = contentPanel.Controls[i];
            if (previousPage == page) continue;
            if (previousPage == studyTimerPage)
            {
                previousPage.Hide();
                continue;
            }

            contentPanel.Controls.Remove(previousPage);
            previousPage.Dispose();
        }

        page.Dock = DockStyle.Fill;
        if (page.Parent != contentPanel)
        {
            // Apply once before the first paint, then whenever this page is shown again.
            ThemeManager.Apply(page);
            page.VisibleChanged += Page_VisibleChanged;
            contentPanel.Controls.Add(page);
        }
        page.Show();
        contentPanel.ResumeLayout();

        foreach (Control control in sidebarPanel.Controls)
        {
            if (control is Button button)
            {
                bool isActive = button == activeButton;
                if (button is SidebarButton sidebarButton) sidebarButton.IsActive = isActive;
                button.BackColor = isActive ? Color.FromArgb(15, 118, 110) : sidebarPanel.BackColor;
                button.ForeColor = isActive ? Color.White : Color.FromArgb(230, 230, 235);
                button.FlatAppearance.MouseOverBackColor = isActive
                    ? Color.FromArgb(20, 138, 128)
                    : Color.FromArgb(48, 48, 58);
                button.FlatAppearance.MouseDownBackColor = isActive
                    ? Color.FromArgb(17, 94, 89)
                    : Color.FromArgb(58, 58, 69);
            }
        }
    }

    /// <summary>
    /// Opens the Dashboard. Its "View all" link switches to the Assignments page.
    /// </summary>
    private void ShowDashboard()
    {
        DashboardControl dashboard = new DashboardControl();
        dashboard.ViewAllAssignmentsRequested += (_, _) => ShowSection(new AssignmentsControl(), assignmentsButton);
        ShowSection(dashboard, dashboardButton);
    }

    private void DashboardButton_Click(object? sender, EventArgs e)
    {
        ShowDashboard();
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
        studyTimerPage ??= new StudyTimerControl();
        ShowSection(studyTimerPage, studyTimerButton);
    }

    private void SettingsButton_Click(object? sender, EventArgs e)
    {
        SettingsControl settings = new SettingsControl();
        settings.TestNotificationRequested += Settings_TestNotificationRequested;
        ShowSection(settings, settingsButton);
    }
}
