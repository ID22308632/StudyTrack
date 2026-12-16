using StudyTrack.Models;
using StudyTrack.Services;

namespace StudyTrack.Tests.Fakes;

// Keep preferences in memory and return a fresh snapshot on each read.
internal class FakeSettingsService : ISettingsService
{
    private AppSettings saved = new();
    public Exception? LoadFailure { get; set; }

    public AppSettings Load()
    {
        if (LoadFailure != null) throw LoadFailure;
        return Copy(saved);
    }

    public void Save(AppSettings settings) => saved = Copy(settings);

    private static AppSettings Copy(AppSettings settings) => new AppSettings
    {
        RemindersEnabled = settings.RemindersEnabled,
        ReminderHoursBefore = settings.ReminderHoursBefore,
        Theme = settings.Theme
    };
}
