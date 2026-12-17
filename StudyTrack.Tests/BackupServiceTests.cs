using Microsoft.Data.Sqlite;
using StudyTrack.Helpers;
using StudyTrack.Services;

namespace StudyTrack.Tests;

public class BackupServiceTests : IDisposable
{
    private readonly DirectoryInfo folder = Directory.CreateTempSubdirectory("StudyTrackBackupTests-");
    private readonly string database;
    private readonly string backup;
    private readonly string safety;
    private readonly BackupService service;

    public BackupServiceTests()
    {
        database = Path.Combine(folder.FullName, "studytrack.db");
        backup = Path.Combine(folder.FullName, "backup.db");
        safety = Path.Combine(folder.FullName, "studytrack.before-restore.db");
        service = new BackupService(database);
    }

    public void Dispose() => folder.Delete(recursive: true);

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
        Assert.False(File.Exists(safety));
    }

    [Fact]
    public void Restore_ReplacesDatabasePreservesSourceAndSavesPreviousVersion()
    {
        CreateDatabase(database, "Original");
        service.BackupDatabase(backup);
        File.Delete(database);
        CreateDatabase(database, "Updated");
        CreateDatabase(safety, "Older safety copy");

        service.RestoreDatabase(backup);

        Assert.Equal("Original", ReadName(database));
        Assert.Equal("Updated", ReadName(safety));
        Assert.Equal("Original", ReadName(backup));
        Assert.Empty(folder.GetFiles("*.tmp"));
    }

    [Fact]
    public void Restore_FromSafetyCopySwapsVersionsWithoutLosingEither()
    {
        CreateDatabase(database, "Current");
        CreateDatabase(safety, "Previous");

        service.RestoreDatabase(safety);

        Assert.Equal("Previous", ReadName(database));
        Assert.Equal("Current", ReadName(safety));
        Assert.Empty(folder.GetFiles("*.tmp"));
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
        CreateDatabase(safety, "Previous");
        if (kind == "missing table")
            CreateDatabase(backup, "Incomplete", complete: false);
        else
            File.WriteAllText(backup, kind == "empty" ? "" : "Not a SQLite database");
        byte[] source = File.ReadAllBytes(backup);

        Assert.Throws<ValidationException>(() => service.RestoreDatabase(backup));

        Assert.Equal("Current", ReadName(database));
        Assert.Equal("Previous", ReadName(safety));
        Assert.Equal(source, File.ReadAllBytes(backup));
        Assert.Empty(folder.GetFiles("*.tmp"));
    }

    [Fact]
    public void Restore_LockedSafetyCopyStopsReplacementAndAllowsRetry()
    {
        CreateDatabase(database, "Current");
        CreateDatabase(backup, "Backup");
        CreateDatabase(safety, "Previous");

        using (File.Open(safety, FileMode.Open, FileAccess.Read, FileShare.None))
        {
            Assert.ThrowsAny<IOException>(() => service.RestoreDatabase(backup));
        }

        Assert.Equal("Current", ReadName(database));
        Assert.Equal("Previous", ReadName(safety));
        Assert.Empty(folder.GetFiles("*.tmp"));

        service.RestoreDatabase(backup);
        Assert.Equal("Backup", ReadName(database));
        Assert.Equal("Current", ReadName(safety));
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
