using Microsoft.Data.Sqlite;
using StudyTrack.Data;
using StudyTrack.Helpers;
using StudyTrack.Models;
using StudyTrack.Services;

namespace StudyTrack.Tests;

public class BackupServiceTests : IDisposable
{
    private readonly DirectoryInfo folder = Directory.CreateTempSubdirectory("StudyTrackBackupTests-");
    private readonly string database;
    private readonly string backup;
    // The single safety file older versions overwrote on every restore. It must be left alone now.
    private readonly string legacySafety;
    private readonly BackupService service;
    private DateTime now = new DateTime(2026, 12, 17, 20, 15, 30, 123);

    public BackupServiceTests()
    {
        database = Path.Combine(folder.FullName, "studytrack.db");
        backup = Path.Combine(folder.FullName, "backup.db");
        legacySafety = Path.Combine(folder.FullName, "studytrack.before-restore.db");
        service = new BackupService(database, () => now);
    }

    public void Dispose()
    {
        // Repositories use pooled connections; close them so the folder can be deleted.
        SqliteConnection.ClearAllPools();
        folder.Delete(recursive: true);
    }

    // Timestamped safety copies, oldest name first.
    private string[] SafetyCopies() => folder.GetFiles("studytrack.before-restore-*.db")
        .Select(file => file.Name).Order(StringComparer.Ordinal).ToArray();

    private string SafetyPath(string name) => Path.Combine(folder.FullName, name);

    // Small SQLite fixtures with the table names checked by the restore service.
    // The course name identifies which version of the database we are reading.
    private static SqliteConnection Open(string path, SqliteOpenMode mode)
    {
        var options = new SqliteConnectionStringBuilder
        {
            DataSource = path,
            Mode = mode,
            Pooling = false
        };
        var connection = new SqliteConnection(options.ToString());
        connection.Open();
        return connection;
    }

    private static void CreateDatabase(string path, string name, bool complete = true)
    {
        using var connection = Open(path, SqliteOpenMode.ReadWriteCreate);
        using var command = connection.CreateCommand();
        command.CommandText = """
            CREATE TABLE Courses (Id INTEGER PRIMARY KEY, Name TEXT);
            CREATE TABLE Assignments (Id INTEGER PRIMARY KEY);
            CREATE TABLE SubTasks (Id INTEGER PRIMARY KEY);
            CREATE TABLE GradeItems (Id INTEGER PRIMARY KEY);
            INSERT INTO Courses (Name) VALUES ($name);
            """;
        command.Parameters.AddWithValue("$name", name);
        command.ExecuteNonQuery();

        if (complete)
        {
            command.CommandText = "CREATE TABLE StudySessions (Id INTEGER PRIMARY KEY);";
            command.ExecuteNonQuery();
        }
    }

    private static string ReadName(string path)
    {
        using var connection = Open(path, SqliteOpenMode.ReadOnly);
        using var command = connection.CreateCommand();
        command.CommandText = "SELECT Name FROM Courses;";
        return Assert.IsType<string>(command.ExecuteScalar());
    }

    [Fact]
    public void Backup_CreatesAndOverwritesASeparateCopy()
    {
        CreateDatabase(database, "Current");

        service.BackupDatabase(backup);
        Assert.Equal(File.ReadAllBytes(database), File.ReadAllBytes(backup));
        File.WriteAllText(backup, "outdated");
        service.BackupDatabase(backup);

        Assert.Equal("Current", ReadName(backup));
        Assert.Equal("Current", ReadName(database));
        Assert.Empty(SafetyCopies());
    }

    [Fact]
    public void Restore_ReplacesDatabasePreservesSourceAndSavesPreviousVersion()
    {
        CreateDatabase(database, "Original");
        service.BackupDatabase(backup);
        File.Delete(database);
        CreateDatabase(database, "Updated");
        CreateDatabase(legacySafety, "Older safety copy");

        string returnedPath = service.RestoreDatabase(backup);

        Assert.Equal("Original", ReadName(database));
        Assert.Equal(new[] { "studytrack.before-restore-20261217-201530-123.db" }, SafetyCopies());
        // The caller is told exactly which safety copy was made.
        Assert.Equal(SafetyPath(SafetyCopies()[0]), returnedPath);
        Assert.Equal("Updated", ReadName(SafetyPath(SafetyCopies()[0])));
        Assert.Equal("Older safety copy", ReadName(legacySafety));
        Assert.Equal("Original", ReadName(backup));
        Assert.Empty(folder.GetFiles("*.tmp"));
    }

    [Fact]
    public void Restore_FromSafetyCopySwapsVersionsWithoutLosingEither()
    {
        CreateDatabase(database, "Current");
        CreateDatabase(legacySafety, "Previous");

        service.RestoreDatabase(legacySafety);

        Assert.Equal("Previous", ReadName(database));
        Assert.Equal("Previous", ReadName(legacySafety));
        Assert.Equal("Current", ReadName(SafetyPath(Assert.Single(SafetyCopies()))));
        Assert.Empty(folder.GetFiles("*.tmp"));
    }

    [Fact]
    public void RestoreTwice_KeepsTheOriginalDataInTheFirstSafetyCopy()
    {
        // The reported bug: the second restore used to overwrite the only copy of the original data.
        string backupA = Path.Combine(folder.FullName, "backup-a.db");
        string backupB = Path.Combine(folder.FullName, "backup-b.db");
        CreateDatabase(database, "Original");
        CreateDatabase(backupA, "Backup A");
        CreateDatabase(backupB, "Backup B");

        service.RestoreDatabase(backupA);
        now = now.AddMinutes(1);
        service.RestoreDatabase(backupB);

        Assert.Equal("Backup B", ReadName(database));
        string[] copies = SafetyCopies();
        Assert.Equal(new[]
        {
            "studytrack.before-restore-20261217-201530-123.db",
            "studytrack.before-restore-20261217-201630-123.db"
        }, copies);
        Assert.Equal("Original", ReadName(SafetyPath(copies[0])));
        Assert.Equal("Backup A", ReadName(SafetyPath(copies[1])));
    }

    [Fact]
    public void RestoresWithinTheSameMillisecond_GetNumberedNamesInsteadOfOverwriting()
    {
        CreateDatabase(database, "First");
        CreateDatabase(backup, "Backup");

        service.RestoreDatabase(backup);
        File.Delete(database);
        CreateDatabase(database, "Second");
        service.RestoreDatabase(backup);
        File.Delete(database);
        CreateDatabase(database, "Third");
        service.RestoreDatabase(backup);

        Assert.Equal(new[]
        {
            "studytrack.before-restore-20261217-201530-123-2.db",
            "studytrack.before-restore-20261217-201530-123-3.db",
            "studytrack.before-restore-20261217-201530-123.db"
        }, SafetyCopies());
        Assert.Equal("First", ReadName(SafetyPath("studytrack.before-restore-20261217-201530-123.db")));
        Assert.Equal("Second", ReadName(SafetyPath("studytrack.before-restore-20261217-201530-123-2.db")));
        Assert.Equal("Third", ReadName(SafetyPath("studytrack.before-restore-20261217-201530-123-3.db")));
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData(null)]
    public void EmptyPaths_AreRejectedByBothOperations(string? path)
    {
        Assert.Throws<ValidationException>(() => service.BackupDatabase(path!));
        Assert.Throws<ValidationException>(() => service.RestoreDatabase(path!));
        Assert.Empty(folder.GetFiles());
    }

    [Fact]
    public void BothOperations_RejectNormalizedPathToCurrentDatabase()
    {
        CreateDatabase(database, "Current");
        string alias = Path.Combine(folder.FullName, ".", "studytrack.db");

        Assert.Throws<ValidationException>(() => service.BackupDatabase(alias));
        Assert.Throws<ValidationException>(() => service.RestoreDatabase(alias));
        Assert.Equal("Current", ReadName(database));
        Assert.Single(folder.GetFiles());
    }

    [Fact]
    public void Restore_MissingBackupLeavesCurrentDatabaseAlone()
    {
        CreateDatabase(database, "Current");

        var error = Assert.Throws<ValidationException>(() => service.RestoreDatabase(backup));

        Assert.Contains("could not be found", error.Message);
        Assert.Equal("Current", ReadName(database));
        Assert.Single(folder.GetFiles());
    }

    [Theory]
    [InlineData("empty")]
    [InlineData("corrupt")]
    [InlineData("missing table")]
    public void Restore_InvalidBackupPreservesCurrentAndSafetyFiles(string kind)
    {
        CreateDatabase(database, "Current");
        CreateDatabase(legacySafety, "Previous");
        if (kind == "missing table")
            CreateDatabase(backup, "Incomplete", complete: false);
        else
            File.WriteAllText(backup, kind == "empty" ? "" : "Not a SQLite database");
        byte[] source = File.ReadAllBytes(backup);

        Assert.Throws<ValidationException>(() => service.RestoreDatabase(backup));

        Assert.Equal("Current", ReadName(database));
        Assert.Equal("Previous", ReadName(legacySafety));
        Assert.Empty(SafetyCopies());
        Assert.Equal(source, File.ReadAllBytes(backup));
        Assert.Empty(folder.GetFiles("*.tmp"));
    }

    [Fact]
    public void Restore_WhenSafetyCopyCannotBeMadeStopsReplacementAndAllowsRetry()
    {
        CreateDatabase(database, "Current");
        CreateDatabase(backup, "Backup");

        // Locking the live database stops the safety copy from being written.
        using (File.Open(database, FileMode.Open, FileAccess.Read, FileShare.None))
        {
            Assert.ThrowsAny<IOException>(() => service.RestoreDatabase(backup));
        }

        Assert.Equal("Current", ReadName(database));
        Assert.Empty(SafetyCopies());
        Assert.Empty(folder.GetFiles("*.tmp"));

        service.RestoreDatabase(backup);
        Assert.Equal("Backup", ReadName(database));
        Assert.Equal("Current", ReadName(SafetyPath(Assert.Single(SafetyCopies()))));
    }

    [Fact]
    public void Restore_AfterNormalUseFailsClearlyWhileTheDatabaseIsOpenElsewhere()
    {
        // Use the database the way the app does: startup, then repositories with pooled connections.
        DatabaseHelper.Initialize(database);
        var courses = new CourseRepository(database);
        Assert.Equal(3, courses.GetAll().Count);
        service.BackupDatabase(backup);
        courses.Add(new Course { Name = "Added after the backup", Code = "NEW1", Instructor = "", Credits = 3, ColorHex = "#3B82F6" });

        // A second StudyTrack window holds its own open connection to the same file.
        // Clearing this process's pools cannot close it, just like a connection in another process.
        using (SqliteConnection otherWindow = DatabaseHelper.GetOpenConnection(database))
        {
            var error = Assert.ThrowsAny<IOException>(() => service.RestoreDatabase(backup));
            Assert.Contains("another StudyTrack window", error.Message);
        }

        // Nothing changed: the live data is intact and no extra safety copy was left behind.
        Assert.Equal(4, courses.GetAll().Count);
        Assert.Empty(SafetyCopies());
        Assert.Empty(folder.GetFiles("*.tmp"));

        // Once the other window is closed, the same restore succeeds despite this process's pooled connections.
        string safetyCopy = service.RestoreDatabase(backup);
        Assert.Equal(3, courses.GetAll().Count);
        Assert.Equal(4, new CourseRepository(safetyCopy).GetAll().Count);
    }

    [Fact]
    public void Backup_MissingDatabaseDoesNotOverwriteExistingBackup()
    {
        CreateDatabase(backup, "Previous");

        Assert.Throws<FileNotFoundException>(() => service.BackupDatabase(backup));

        Assert.Equal("Previous", ReadName(backup));
        Assert.False(File.Exists(database));
    }
}
