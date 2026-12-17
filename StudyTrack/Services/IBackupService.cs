namespace StudyTrack.Services;

public interface IBackupService
{
    void BackupDatabase(string destinationPath);
    // Returns the path of the safety copy made from the data that was replaced.
    string RestoreDatabase(string sourcePath);
}
