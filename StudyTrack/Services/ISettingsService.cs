using StudyTrack.Models;

namespace StudyTrack.Services;

public interface ISettingsService
{
    AppSettings Load();
    void Save(AppSettings settings);
}
