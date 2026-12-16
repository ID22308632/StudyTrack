namespace StudyTrack.Services;

public interface IBackupService
{
    void BackupDatabase(string destinationPath);
    void RestoreDatabase(string sourcePath);
}
