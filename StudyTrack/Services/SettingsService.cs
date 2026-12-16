using System.Diagnostics;
using System.Text.Json;
using StudyTrack.Helpers;
using StudyTrack.Models;

namespace StudyTrack.Services;

/// <summary>
/// Reads and writes JSON preferences, falling back to defaults when loading fails.
/// </summary>
public class SettingsService : ISettingsService
{
    private readonly string filePath;
    private static readonly JsonSerializerOptions JsonOptions = new JsonSerializerOptions
    {
        WriteIndented = true,
        PropertyNameCaseInsensitive = true
    };

    // The optional path allows a quick check to use an isolated temporary file.
    public SettingsService(string? settingsFilePath = null)
    {
        filePath = settingsFilePath ?? Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "StudyTrack", "settings.json");
    }

    public AppSettings Load()
    {
        try
        {
            if (!File.Exists(filePath)) return new AppSettings();

            AppSettings? settings = JsonSerializer.Deserialize<AppSettings>(File.ReadAllText(filePath), JsonOptions);
            if (settings is null) return new AppSettings();
            Validate(settings);
            settings.Theme ??= "Light";
            return settings;
        }
        catch (Exception exception)
        {
            // Missing, unreadable, malformed, or invalid settings must not prevent startup.
            Debug.WriteLine(exception);
            return new AppSettings();
        }
    }

    public void Save(AppSettings settings)
    {
        Validate(settings);
        try
        {
            string? directory = Path.GetDirectoryName(filePath);
            if (!string.IsNullOrEmpty(directory)) Directory.CreateDirectory(directory);

            // Finish writing a temporary file before replacing the previous settings.
            string temporaryPath = filePath + ".tmp";
            File.WriteAllText(temporaryPath, JsonSerializer.Serialize(settings, JsonOptions));
            File.Move(temporaryPath, filePath, overwrite: true);
        }
        catch (Exception exception)
        {
            throw new InvalidOperationException("Could not save your settings. Please try again.", exception);
        }
    }

    private static void Validate(AppSettings settings)
    {
        if (settings is null) throw new ValidationException("Settings are required.");
        if (settings.ReminderHoursBefore < 1 || settings.ReminderHoursBefore > 168)
            throw new ValidationException("Reminder hours must be between 1 and 168.");
    }
}
