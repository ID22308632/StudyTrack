using System.ComponentModel;
using System.Diagnostics;
using StudyTrack.Helpers;
using StudyTrack.Models;

namespace StudyTrack.Forms;

/// <summary>
/// Edits reminder and appearance preferences and offers file transfers.
/// </summary>
public partial class SettingsControl : UserControl
{
    private const string CsvFilter = "CSV files (*.csv)|*.csv";
    private const string DatabaseFilter = "StudyTrack database (*.db)|*.db";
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
            themeComboBox.SelectedItem = ThemeManager.CurrentName;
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

    private void ThemeComboBox_SelectedIndexChanged(object? sender, EventArgs e)
    {
        if (IsInDesigner || themeComboBox.SelectedItem is not string theme ||
            theme == ThemeManager.CurrentName) return;

        ThemeManager.SetTheme(theme);
        try
        {
            // Keep unsaved reminder edits in the controls until the user clicks Save.
            var settings = new AppSettings
            {
                RemindersEnabled = loadedSettings.RemindersEnabled,
                ReminderHoursBefore = loadedSettings.ReminderHoursBefore,
                Theme = ThemeManager.CurrentName
            };
            AppServices.SettingsService.Save(settings);
            loadedSettings = settings;
        }
        catch (Exception exception)
        {
            savedLabel.Visible = false;
            ShowError("Your theme has been applied, but we couldn't save it. " +
                "StudyTrack may restore your previously saved theme the next time it starts.", exception);
        }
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
                Theme = ThemeManager.CurrentName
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

    private void ExportButton_Click(object? sender, EventArgs e)
    {
        try
        {
            using SaveFileDialog dialog = new SaveFileDialog
            {
                Title = "Export assignments to CSV",
                Filter = CsvFilter,
                FileName = "assignments.csv"
            };
            if (dialog.ShowDialog(this) != DialogResult.OK) return;

            AppServices.DataTransferService.ExportAssignmentsToCsv(dialog.FileName);
            ShowInformation("Assignments exported to CSV.");
        }
        catch (Exception exception)
        {
            ShowError("We couldn't export the assignments. Try saving to another folder.", exception);
        }
    }

    private void ImportButton_Click(object? sender, EventArgs e)
    {
        try
        {
            using OpenFileDialog dialog = new OpenFileDialog
            {
                Title = "Import assignments from CSV",
                Filter = CsvFilter
            };
            if (dialog.ShowDialog(this) != DialogResult.OK) return;

            ImportResult result = AppServices.DataTransferService.ImportAssignmentsFromCsv(dialog.FileName);
            string summary = $"{result.ImportedCount} imported, {result.DuplicateCount} skipped as duplicates";
            if (result.SkippedCount > 0)
            {
                summary += $", {result.SkippedCount} skipped because of errors";
            }
            summary += ".";
            if (result.Messages.Count > 0)
            {
                summary += "\n\n" + string.Join(Environment.NewLine, result.Messages.Take(10));
            }
            ShowInformation(summary);
        }
        catch (Exception exception)
        {
            ShowError("We couldn't import the assignments. Check the CSV file and try again.", exception);
        }
    }

    private void BackupButton_Click(object? sender, EventArgs e)
    {
        try
        {
            using SaveFileDialog dialog = new SaveFileDialog
            {
                Title = "Backup database",
                Filter = DatabaseFilter,
                FileName = $"studytrack-backup-{DateTime.Today:yyyy-MM-dd}.db"
            };
            if (dialog.ShowDialog(this) != DialogResult.OK) return;

            AppServices.BackupService.BackupDatabase(dialog.FileName);
            ShowInformation("Database backup saved.");
        }
        catch (Exception exception)
        {
            ShowError("We couldn't save the backup. Try saving to another folder.", exception);
        }
    }

    private void RestoreButton_Click(object? sender, EventArgs e)
    {
        string safetyCopyPath;
        try
        {
            using OpenFileDialog dialog = new OpenFileDialog
            {
                Title = "Restore database",
                Filter = DatabaseFilter
            };
            if (dialog.ShowDialog(this) != DialogResult.OK) return;

            DialogResult answer = MessageBox.Show(this,
                "Restoring this backup will replace all current StudyTrack data and restart the app.\n\nContinue?",
                "Restore database", MessageBoxButtons.YesNo, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2);
            if (answer != DialogResult.Yes) return;

            safetyCopyPath = AppServices.BackupService.RestoreDatabase(dialog.FileName);
        }
        catch (Exception exception)
        {
            // Include the short reason, as the startup database error does.
            ShowError("We couldn't restore the database. Check the backup file and try again.\n\n" +
                $"Reason: {exception.Message}", exception);
            return;
        }

        // The data has already been restored even if Windows cannot restart the app.
        try
        {
            // Tell the user where their previous data went, in case they need it back.
            ShowInformation("Database restored.\n\n" +
                $"Your previous data was saved as:\n{Path.GetFileName(safetyCopyPath)}\n\n" +
                $"in the folder:\n{Path.GetDirectoryName(safetyCopyPath)}\n\n" +
                "StudyTrack will now restart.");
            // Not Application.Restart(): the new copy must know to wait for this one to close.
            SingleInstance.RestartApplication();
        }
        catch (Exception exception)
        {
            Debug.WriteLine(exception);
            MessageBox.Show("The database was restored, but StudyTrack couldn't restart. Please close and reopen the app.",
                "StudyTrack", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    private void ShowInformation(string message)
    {
        MessageBox.Show(this, message, "StudyTrack", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    private void ShowError(string message, Exception exception)
    {
        Debug.WriteLine(exception);
        MessageBox.Show(this, exception is ValidationException ? exception.Message : message,
            "StudyTrack", MessageBoxButtons.OK, MessageBoxIcon.Warning);
    }
}
