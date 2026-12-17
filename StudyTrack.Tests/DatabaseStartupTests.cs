using Microsoft.Data.Sqlite;
using StudyTrack.Data;

namespace StudyTrack.Tests;

/// <summary>
/// Checks that database startup fails with a clear, catchable error and never changes a bad file.
/// </summary>
public class DatabaseStartupTests : IDisposable
{
    private readonly DirectoryInfo folder = Directory.CreateTempSubdirectory("StudyTrackStartupTests-");

    public void Dispose()
    {
        // A failed start can leave a pooled handle on the bad file. Release it before deleting.
        foreach (string file in Directory.EnumerateFiles(folder.FullName, "*", SearchOption.AllDirectories))
        {
            ReleasePooledHandle(file);
        }
        folder.Delete(recursive: true);
    }

    private static void ReleasePooledHandle(string path)
    {
        // The pool is keyed by connection string, so match the one DatabaseHelper builds.
        var connectionString = new SqliteConnectionStringBuilder
        {
            DataSource = path,
            Mode = SqliteOpenMode.ReadWriteCreate
        };
        using var connection = new SqliteConnection(connectionString.ToString());
        SqliteConnection.ClearPool(connection);
    }

    [Fact]
    public void Initialize_WhenPathIsAFolder_ThrowsStartupErrorWithPathAndReason()
    {
        string path = Path.Combine(folder.FullName, "studytrack.db");
        Directory.CreateDirectory(path);

        var error = Assert.Throws<DatabaseStartupException>(() => DatabaseHelper.Initialize(path));

        Assert.Equal(path, error.DatabasePath);
        Assert.Contains("unable to open database file", error.Reason);
        Assert.True(Directory.Exists(path));
    }

    [Fact]
    public void Initialize_WhenFileIsNotSqlite_ThrowsStartupErrorAndLeavesFileUnchanged()
    {
        string path = Path.Combine(folder.FullName, "studytrack.db");
        byte[] junk = "this is not a sqlite database"u8.ToArray();
        File.WriteAllBytes(path, junk);

        // Opening such a file succeeds; SQLite only notices when it first reads it.
        var error = Assert.Throws<DatabaseStartupException>(() => DatabaseHelper.Initialize(path));

        Assert.Equal(path, error.DatabasePath);
        Assert.Contains("file is not a database", error.Reason);
        ReleasePooledHandle(path);
        Assert.Equal(junk, File.ReadAllBytes(path));
    }

    [Fact]
    public void Initialize_WhenParentFolderCannotBeCreated_ThrowsStartupError()
    {
        // A file where the StudyTrack folder should be stops the folder from being created.
        string blockingFile = Path.Combine(folder.FullName, "StudyTrack");
        File.WriteAllText(blockingFile, "not a folder");
        string path = Path.Combine(blockingFile, "studytrack.db");

        var error = Assert.Throws<DatabaseStartupException>(() => DatabaseHelper.Initialize(path));

        Assert.Equal(path, error.DatabasePath);
        Assert.False(string.IsNullOrWhiteSpace(error.Reason));
        Assert.IsAssignableFrom<IOException>(error.InnerException!.GetBaseException());
        Assert.Equal("not a folder", File.ReadAllText(blockingFile));
    }

    [Fact]
    public void StartupError_IsStillAnInvalidOperationException()
    {
        // Existing callers that catch InvalidOperationException keep working.
        string path = Path.Combine(folder.FullName, "studytrack.db");
        Directory.CreateDirectory(path);

        Assert.ThrowsAny<InvalidOperationException>(() => DatabaseHelper.Initialize(path));
    }

    [Fact]
    public void Initialize_WithNewTemporaryPath_StartsNormally()
    {
        string path = Path.Combine(folder.FullName, "data", "studytrack.db");

        DatabaseHelper.Initialize(path);

        Assert.True(File.Exists(path));
        Assert.True(DatabaseHelper.IsValidBackup(path));
    }
}
