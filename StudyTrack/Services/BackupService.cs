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

    /// <summary>
    /// Replaces the database with a validated backup and returns the path of the
    /// safety copy that now holds the data that was replaced.
    /// </summary>
    public string RestoreDatabase(string sourcePath)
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

            // Close this app's idle pooled connections, then make sure nothing else
            // still has the file open before any safety copy is made.
            SqliteConnection.ClearAllPools();
            EnsureDatabaseIsNotInUse();

            // Every restore keeps its own safety copy, so an earlier one is never overwritten.
            string safetyPath = CreateSafetyCopyPath();
            File.Copy(databasePath, safetyPath, overwrite: false);
            SqliteConnection.ClearAllPools();
            // Replacing from the same folder avoids writing a partial database if copying fails.
            File.Move(temporaryPath, databasePath, overwrite: true);
            return safetyPath;
        }
        finally
        {
            File.Delete(temporaryPath);
        }
    }

    /// <summary>
    /// Windows cannot replace a file that another program has open. Another StudyTrack
    /// window keeps its own SQLite connections, which this app cannot close, so we check
    /// first and explain the problem instead of failing halfway with "Access denied".
    /// </summary>
    private void EnsureDatabaseIsNotInUse()
    {
        const int ErrorSharingViolation = unchecked((int)0x80070020);
        const int ErrorLockViolation = unchecked((int)0x80070021);

        try
        {
            // Opening with FileShare.None only succeeds when no one else has the file open.
            // The stream is closed straight away; nothing is read or written.
            using FileStream check = new FileStream(databasePath, FileMode.Open, FileAccess.ReadWrite, FileShare.None);
        }
        catch (IOException exception) when (exception.HResult is ErrorSharingViolation or ErrorLockViolation)
        {
            throw new IOException(
                "The current database is open in another program, most likely another StudyTrack window " +
                "that is still running. Close all other StudyTrack windows and try again.",
                exception);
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
