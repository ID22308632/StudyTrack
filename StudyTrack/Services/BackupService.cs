using System.Globalization;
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
    private readonly Func<DateTime> clock;

    public BackupService() : this(DatabaseHelper.DatabaseFilePath)
    {
    }

    // A separate database path lets tests exercise restore without touching user data.
    // The optional clock lets tests choose the time used in safety copy names.
    public BackupService(string databasePath, Func<DateTime>? clock = null)
    {
        this.databasePath = Path.GetFullPath(databasePath);
        this.clock = clock ?? (() => DateTime.Now);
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

        string temporaryPath = databasePath + "." + Guid.NewGuid().ToString("N") + ".tmp";

        try
        {
            // Stage the selected file first, in case the user picked a safety copy itself.
            File.Copy(sourcePath, temporaryPath);
            File.SetAttributes(temporaryPath, FileAttributes.Normal);
            ValidateBackup(temporaryPath);

            // Every restore keeps its own safety copy, so an earlier one is never overwritten.
            SqliteConnection.ClearAllPools();
            File.Copy(databasePath, CreateSafetyCopyPath(), overwrite: false);
            SqliteConnection.ClearAllPools();
            // Replacing from the same folder avoids writing a partial database if copying fails.
            File.Move(temporaryPath, databasePath, overwrite: true);
        }
        finally
        {
            File.Delete(temporaryPath);
        }
    }

    /// <summary>
    /// Returns an unused name beside the database, such as studytrack.before-restore-20261217-201530-123.db.
    /// Old safety copies are kept; nothing here deletes or replaces a file.
    /// </summary>
    private string CreateSafetyCopyPath()
    {
        string folder = Path.GetDirectoryName(databasePath)!;
        string name = Path.GetFileNameWithoutExtension(databasePath);
        string stamp = clock().ToString("yyyyMMdd-HHmmss-fff", CultureInfo.InvariantCulture);
        string path = Path.Combine(folder, $"{name}.before-restore-{stamp}.db");

        // Two restores within the same millisecond get a number instead of sharing a name.
        for (int number = 2; File.Exists(path); number++)
        {
            path = Path.Combine(folder, $"{name}.before-restore-{stamp}-{number}.db");
        }

        return path;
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
