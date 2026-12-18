using System.ComponentModel;
using System.Diagnostics;
using System.Media;
using StudyTrack.Helpers;
using StudyTrack.Models;

namespace StudyTrack.Forms;

/// <summary>
/// Connects the countdown to the selected course and displays completed study sessions.
/// </summary>
public partial class StudyTimerControl : UserControl
{
    private readonly PomodoroTimer pomodoro = new PomodoroTimer();
    private StudySession? currentWork;
    private bool needsRefresh = true;

    public StudyTimerControl()
    {
        InitializeComponent();
        pomodoro.SessionCompleted += SessionCompleted;
        UpdateTimerDisplay();
    }

    private bool IsInDesigner => DesignMode || LicenseManager.UsageMode == LicenseUsageMode.Designtime;

    private void StudyTimerControl_Load(object? sender, EventArgs e)
    {
        if (!IsInDesigner && needsRefresh) RefreshPage();
    }

    private void StudyTimerControl_VisibleChanged(object? sender, EventArgs e)
    {
        if (IsInDesigner) return;

        // Hiding the page only schedules a refresh. The countdown keeps running.
        if (!Visible) needsRefresh = true;
        else if (IsHandleCreated && needsRefresh) RefreshPage();
    }

    private void RefreshPage()
    {
        needsRefresh = false;
        try
        {
            int? selectedId = currentWork?.CourseId ?? (courseComboBox.SelectedItem as Course)?.Id;
            List<Course> courses = AppServices.CourseService.GetAll().OrderBy(course => course.Name).ToList();
            Course? selected = courses.FirstOrDefault(course => course.Id == selectedId);

            // A course may have been deleted on the Courses page during a round.
            if (currentWork != null && selected is null)
            {
                ResetTimer();
                messageLabel.Text = "The course was removed. Please start a new session.";
            }

            courseComboBox.DataSource = courses;
            courseComboBox.SelectedItem = selected ?? courses.FirstOrDefault();
            UpdateTimerDisplay();
            RefreshHistory();
        }
        catch (Exception exception)
        {
            ShowError("We couldn't load your courses. Please open this page again.", exception);
        }
    }

    private void CourseComboBox_SelectionChangeCommitted(object? sender, EventArgs e)
    {
        messageLabel.Text = string.Empty;
        RefreshHistory();
    }

    private void RefreshHistory()
    {
        sessionList.SetData(Array.Empty<BadgeListRow>());
        todayValueLabel.Text = weekValueLabel.Text = "—";
        try
        {
            var service = AppServices.StudySessionService;
            if (courseComboBox.SelectedItem is Course course)
            {
                todayValueLabel.Text = StudyDisplay.FormatDuration(service.GetMinutesToday(course.Id));
                weekValueLabel.Text = StudyDisplay.FormatDuration(service.GetMinutesThisWeek(course.Id));
            }

            // Totals belong to the selected course, but history covers all courses.
            // The list shows as many rows as fit, so asking for 20 is plenty.
            var courses = courseComboBox.Items.Cast<Course>().ToDictionary(item => item.Id);
            DateTime now = DateTime.Now;
            List<BadgeListRow> rows = new();
            foreach (StudySession session in service.GetRecentSessions(20))
            {
                courses.TryGetValue(session.CourseId, out Course? sessionCourse);
                rows.Add(new BadgeListRow(
                    sessionCourse?.Name ?? "Unknown course",
                    StudyDisplay.FormatSessionTime(session.StartTime, now),
                    CourseDisplay.ParseColor(sessionCourse?.ColorHex),
                    StudyDisplay.FormatDuration(session.DurationMinutes),
                    Tone.Accent));
            }
            sessionList.SetData(rows);
        }
        catch (Exception exception)
        {
            ShowError("We couldn't refresh your study history. Please try again.", exception);
        }
    }

    private void StartButton_Click(object? sender, EventArgs e)
    {
        if (pomodoro.Mode == PomodoroMode.Work && currentWork is null)
        {
            if (courseComboBox.SelectedItem is not Course course)
            {
                MessageBox.Show(this, "Please select a course first. You can add one on the Courses page.",
                    "Study Timer", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            // Resuming after a pause keeps the original course, start time and work length.
            currentWork = new StudySession
            {
                CourseId = course.Id,
                StartTime = DateTime.Now,
                DurationMinutes = pomodoro.WorkMinutes
            };
        }

        messageLabel.Text = string.Empty;
        pomodoro.Start();
        UpdateTimerDisplay();
    }

    private void PauseButton_Click(object? sender, EventArgs e)
    {
        pomodoro.Pause();
        UpdateTimerDisplay();
    }

    private void ResetButton_Click(object? sender, EventArgs e)
    {
        ResetTimer();
    }

    private void ResetTimer()
    {
        currentWork = null;
        pomodoro.Reset();
        messageLabel.Text = string.Empty;
        UpdateTimerDisplay();
    }

    private void Length_ValueChanged(object? sender, EventArgs e)
    {
        try
        {
            if (sender == workNumeric)
            {
                pomodoro.WorkMinutes = (int)workNumeric.Value;
                // Changing a paused work length starts a fresh countdown on the next Start.
                currentWork = null;
            }
            else
            {
                pomodoro.BreakMinutes = (int)breakNumeric.Value;
            }

            messageLabel.Text = string.Empty;
            UpdateTimerDisplay();
        }
        catch (Exception exception)
        {
            ShowError("We couldn't change the timer length. Please try again.", exception);
        }
    }

    private void CountdownTimer_Tick(object? sender, EventArgs e)
    {
        try
        {
            pomodoro.Tick();
            UpdateTimerDisplay();
        }
        catch (Exception exception)
        {
            // Pause before reporting an unexpected error so it cannot repeat every second.
            pomodoro.Pause();
            countdownTimer.Stop();
            ShowError("The timer paused unexpectedly. Please reset it and try again.", exception);
        }
    }

    private void UpdateTimerDisplay()
    {
        int seconds = pomodoro.RemainingSeconds;
        timerRing.CenterText = $"{seconds / 60:00}:{seconds % 60:00}";
        timerRing.Caption = StudyDisplay.GetTimerCaption(pomodoro.Mode, pomodoro.WorkMinutes, pomodoro.BreakMinutes);
        timerRing.Value = pomodoro.ProgressPercent;
        // Green during a break, so the two kinds of round are easy to tell apart.
        timerRing.Tone = pomodoro.Mode == PomodoroMode.Work ? Tone.Accent : Tone.Success;
        countdownTimer.Enabled = pomodoro.IsRunning;
        startButton.Enabled = !pomodoro.IsRunning;
        pauseButton.Enabled = pomodoro.IsRunning;
        workNumeric.Enabled = breakNumeric.Enabled = !pomodoro.IsRunning;
        courseComboBox.Enabled = !pomodoro.IsRunning && currentWork is null && courseComboBox.Items.Count > 0;
    }

    private void SessionCompleted(PomodoroMode completedMode)
    {
        if (completedMode == PomodoroMode.Work && currentWork != null)
        {
            StudySession session = currentWork;
            currentWork = null;
            try
            {
                AppServices.StudySessionService.SaveSession(session.CourseId, session.StartTime, session.DurationMinutes);
                RefreshHistory();
            }
            catch (Exception exception)
            {
                ShowError("Your work session finished, but we couldn't save it.", exception);
            }
        }

        UpdateTimerDisplay();
        messageLabel.Text = completedMode == PomodoroMode.Work
            ? "Work session complete, take a break"
            : "Break over";

        try
        {
            SystemSounds.Asterisk.Play();
            if (!Visible)
            {
                MessageBox.Show(FindForm(), messageLabel.Text, "Study Timer",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
        catch (Exception exception)
        {
            ShowError("We couldn't play the timer notification.", exception);
        }
    }

    private void ShowError(string message, Exception exception)
    {
        Debug.WriteLine(exception);
        MessageBox.Show(FindForm(), exception is ValidationException ? exception.Message : message,
            "StudyTrack", MessageBoxButtons.OK, MessageBoxIcon.Warning);
    }
}
