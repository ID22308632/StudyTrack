using Microsoft.Data.Sqlite;
using StudyTrack.Data;
using StudyTrack.Helpers;

namespace StudyTrack.Services;

/// <summary>
/// Copies the StudyTrack database and protects the current data during a restore.
/// </summary>
public class BackupService : IBackupService
{
    private readonly string databasePath;

    public BackupService() : this(DatabaseHelper.DatabaseFilePath)
    {
    }

    // A separate database path lets tests exercise restore without touching user data.
    public BackupService(string databasePath)
    {
        this.databasePath = Path.GetFullPath(databasePath);
    }

    public void BackupDatabase(string destinationPath)
    {
        CheckPath(destinationPath);
        SqliteConnection.ClearAllPools();
        File.Copy(databasePath, destinationPath, overwrite: true);
    }

    public void RestoreDatabase(string sourcePath)
    {
        CheckPath(sourcePath);
        if (!File.Exists(sourcePath))
        {
            throw new ValidationException("The selected backup could not be found. Please choose another file.");
        }

        string safetyPath = Path.ChangeExtension(databasePath, "before-restore.db");
        string temporaryPath = databasePath + "." + Guid.NewGuid().ToString("N") + ".tmp";

        try
        {
            // Stage the selected file first, in case the user picked the safety copy itself.
            File.Copy(sourcePath, temporaryPath);
            File.SetAttributes(temporaryPath, FileAttributes.Normal);
            ValidateBackup(temporaryPath);

            BackupDatabase(safetyPath);
            SqliteConnection.ClearAllPools();
            // Replacing from the same folder avoids writing a partial database if copying fails.
            File.Move(temporaryPath, databasePath, overwrite: true);
        }
        finally
        {
            File.Delete(temporaryPath);
        }
    }

    private void CheckPath(string path)
    {
        if (string.IsNullOrWhiteSpace(path) ||
            string.Equals(Path.GetFullPath(path), databasePath, StringComparison.OrdinalIgnoreCase))
        {
            throw new ValidationException("Choose a backup file separate from the current StudyTrack database.");
        }
    }

    private static void ValidateBackup(string path)
    {
        const string message = "Choose a valid StudyTrack SQLite backup containing Courses, Assignments, SubTasks, GradeItems and StudySessions.";
        try
        {
            if (!DatabaseHelper.IsValidBackup(path)) throw new ValidationException(message);
        }
        catch (SqliteException)
        {
            throw new ValidationException(message);
        }
    }
}
