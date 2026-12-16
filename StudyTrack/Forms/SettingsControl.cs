using System.ComponentModel;
using System.Diagnostics;
using StudyTrack.Helpers;
using StudyTrack.Models;

namespace StudyTrack.Forms;

/// <summary>
/// Edits reminder preferences using the shared settings service.
/// </summary>
public partial class SettingsControl : UserControl
{
    private AppSettings loadedSettings = new AppSettings();
    private bool needsRefresh = true;

    public event EventHandler? TestNotificationRequested;

    public SettingsControl()
    {
        InitializeComponent();
    }

    private bool IsInDesigner => DesignMode || LicenseManager.UsageMode == LicenseUsageMode.Designtime;

    private void SettingsControl_Load(object? sender, EventArgs e)
    {
        if (!IsInDesigner && needsRefresh) LoadSettings();
    }

    private void SettingsControl_VisibleChanged(object? sender, EventArgs e)
    {
        if (IsInDesigner) return;
        if (!Visible) needsRefresh = true;
        else if (IsHandleCreated && needsRefresh) LoadSettings();
    }

    private void LoadSettings()
    {
        needsRefresh = false;
        try
        {
            loadedSettings = AppServices.SettingsService.Load();
            remindersCheckBox.Checked = loadedSettings.RemindersEnabled;
            hoursNumeric.Value = loadedSettings.ReminderHoursBefore;
            hoursNumeric.Enabled = remindersCheckBox.Checked;
            savedLabel.Visible = false;
        }
        catch (Exception exception) { ShowError("We couldn't load your settings. Please try again.", exception); }
    }

    private void ReminderSetting_Changed(object? sender, EventArgs e)
    {
        hoursNumeric.Enabled = remindersCheckBox.Checked;
        savedLabel.Visible = false;
    }

    private void TestNotificationButton_Click(object? sender, EventArgs e)
    {
        TestNotificationRequested?.Invoke(this, EventArgs.Empty);
    }

    private void SaveButton_Click(object? sender, EventArgs e)
    {
        try
        {
            AppSettings settings = new AppSettings
            {
                RemindersEnabled = remindersCheckBox.Checked,
                ReminderHoursBefore = decimal.ToInt32(hoursNumeric.Value),
                // This page does not edit the theme preference yet.
                Theme = loadedSettings.Theme
            };
            AppServices.SettingsService.Save(settings);
            loadedSettings = settings;
            savedLabel.Visible = true;
        }
        catch (Exception exception)
        {
            savedLabel.Visible = false;
            ShowError("We couldn't save your settings. Please try again.", exception);
        }
    }

    private void ShowError(string message, Exception exception)
    {
        Debug.WriteLine(exception);
        MessageBox.Show(this, exception is ValidationException ? exception.Message : message,
            "StudyTrack", MessageBoxButtons.OK, MessageBoxIcon.Warning);
    }
}
