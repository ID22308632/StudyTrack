using System.Globalization;
using Microsoft.Data.Sqlite;
using StudyTrack.Models;

namespace StudyTrack.Data;

/// <summary>
/// Creates the local database, opens connections, and adds initial sample data.
/// </summary>
public static class DatabaseHelper
{
    private static readonly string DatabaseFolder = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
        "StudyTrack");

    public static string DatabaseFilePath { get; } = Path.Combine(DatabaseFolder, "studytrack.db");

    /// <summary>
    /// Inspect a backup without creating a database or keeping the file open afterwards.
    /// </summary>
    public static bool IsValidBackup(string filePath)
    {
        SqliteConnectionStringBuilder connectionString = new SqliteConnectionStringBuilder
        {
            DataSource = filePath,
            Mode = SqliteOpenMode.ReadOnly,
            Pooling = false
        };

        using SqliteConnection connection = new SqliteConnection(connectionString.ToString());
        connection.Open();
        using SqliteCommand command = connection.CreateCommand();
        command.CommandText = "PRAGMA quick_check;";
        if (command.ExecuteScalar() as string != "ok") return false;

        command.CommandText = "SELECT COUNT(*) FROM sqlite_schema WHERE type = 'table' AND name = $name COLLATE NOCASE;";
        SqliteParameter name = command.Parameters.Add("$name", SqliteType.Text);
        string[] requiredTables = { "Courses", "Assignments", "SubTasks", "GradeItems", "StudySessions" };
        foreach (string table in requiredTables)
        {
            name.Value = table;
            if (Convert.ToInt32(command.ExecuteScalar()) != 1) return false;
        }

        return true;
    }

    /// <summary>
    /// Prepares the database before the main form opens. Safe to call again.
    /// </summary>
    public static void Initialize() => Initialize(DatabaseFilePath);

    public static void Initialize(string databasePath)
    {
        try
        {
            using SqliteConnection connection = GetOpenConnection(databasePath);

            // Disposing an uncommitted transaction rolls back incomplete setup.
            using SqliteTransaction transaction = connection.BeginTransaction();
            CreateTables(connection, transaction);
            InsertSampleData(connection, transaction);
            transaction.Commit();
        }
        catch (Exception exception)
        {
            // Covers every startup step: creating the folder, opening the file and the first
            // query (a non-SQLite file only fails once SQLite reads it). The file is left untouched.
            throw new DatabaseStartupException(databasePath, exception);
        }
    }

    /// <summary>
    /// Returns a new open connection with foreign keys enabled. The caller must dispose it.
    /// </summary>
    public static SqliteConnection GetOpenConnection() => GetOpenConnection(DatabaseFilePath);

    public static SqliteConnection GetOpenConnection(string databasePath)
    {
        SqliteConnection? connection = null;

        try
        {
            Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(databasePath))!);

            SqliteConnectionStringBuilder connectionString = new SqliteConnectionStringBuilder
            {
                DataSource = databasePath,
                Mode = SqliteOpenMode.ReadWriteCreate
            };

            connection = new SqliteConnection(connectionString.ToString());
            connection.Open();

            // SQLite requires this setting on every connection, before starting a transaction.
            using SqliteCommand command = connection.CreateCommand();
            command.CommandText = "PRAGMA foreign_keys = ON;";
            command.ExecuteNonQuery();

            return connection;
        }
        catch (Exception exception)
        {
            connection?.Dispose();
            throw new InvalidOperationException(
                $"Could not open the StudyTrack database at '{databasePath}'. {exception.Message}",
                exception);
        }
    }

    private static void CreateTables(SqliteConnection connection, SqliteTransaction transaction)
    {
        using SqliteCommand command = connection.CreateCommand();
        command.Transaction = transaction;

        // Dates use ISO 8601 TEXT, enums and booleans use INTEGER, and doubles use REAL.
        command.CommandText = """
            CREATE TABLE IF NOT EXISTS Courses (
                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                Name TEXT NOT NULL,
                Code TEXT NOT NULL,
                Instructor TEXT NOT NULL,
                Credits INTEGER NOT NULL,
                ColorHex TEXT NOT NULL
            );

            CREATE TABLE IF NOT EXISTS Assignments (
                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                Title TEXT NOT NULL,
                Description TEXT NOT NULL,
                CourseId INTEGER NOT NULL,
                DueDate TEXT NOT NULL,
                Priority INTEGER NOT NULL,
                Category INTEGER NOT NULL,
                Status INTEGER NOT NULL,
                EstimatedHours REAL NOT NULL,
                CompletedDate TEXT,
                FOREIGN KEY (CourseId) REFERENCES Courses(Id) ON DELETE CASCADE
            );

            CREATE TABLE IF NOT EXISTS SubTasks (
                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                AssignmentId INTEGER NOT NULL,
                Title TEXT NOT NULL,
                IsDone INTEGER NOT NULL,
                FOREIGN KEY (AssignmentId) REFERENCES Assignments(Id) ON DELETE CASCADE
            );

            CREATE TABLE IF NOT EXISTS GradeItems (
                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                CourseId INTEGER NOT NULL,
                Name TEXT NOT NULL,
                ScoreObtained REAL NOT NULL,
                MaxScore REAL NOT NULL,
                WeightPercent REAL NOT NULL,
                FOREIGN KEY (CourseId) REFERENCES Courses(Id) ON DELETE CASCADE
            );

            CREATE TABLE IF NOT EXISTS StudySessions (
                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                CourseId INTEGER NOT NULL,
                StartTime TEXT NOT NULL,
                DurationMinutes INTEGER NOT NULL,
                FOREIGN KEY (CourseId) REFERENCES Courses(Id) ON DELETE CASCADE
            );
            """;

        command.ExecuteNonQuery();
    }

    private static void InsertSampleData(SqliteConnection connection, SqliteTransaction transaction)
    {
        using SqliteCommand checkCommand = connection.CreateCommand();
        checkCommand.Transaction = transaction;
        checkCommand.CommandText = """
            SELECT EXISTS (SELECT 1 FROM Courses)
                OR EXISTS (SELECT 1 FROM Assignments)
                OR EXISTS (SELECT 1 FROM SubTasks)
                OR EXISTS (SELECT 1 FROM GradeItems)
                OR EXISTS (SELECT 1 FROM StudySessions);
            """;

        // Leave existing user data alone, even if only one of the tables contains rows.
        if (Convert.ToInt64(checkCommand.ExecuteScalar()) != 0)
        {
            return;
        }

        Course[] courses =
        {
            new Course
            {
                Name = "Desktop Application Development",
                Code = "CMPE424",
                Instructor = "Sample Instructor 1",
                Credits = 3,
                ColorHex = "#3B82F6"
            },
            new Course
            {
                Name = "Programming Fundamentals",
                Code = "CS101",
                Instructor = "Sample Instructor 2",
                Credits = 3,
                ColorHex = "#10B981"
            },
            new Course
            {
                Name = "Database Systems",
                Code = "CS202",
                Instructor = "Sample Instructor 3",
                Credits = 3,
                ColorHex = "#F59E0B"
            }
        };

        foreach (Course course in courses)
        {
            using SqliteCommand command = connection.CreateCommand();
            command.Transaction = transaction;
            command.CommandText = """
                INSERT INTO Courses (Name, Code, Instructor, Credits, ColorHex)
                VALUES ($name, $code, $instructor, $credits, $colorHex);
                SELECT last_insert_rowid();
                """;
            command.Parameters.AddWithValue("$name", course.Name);
            command.Parameters.AddWithValue("$code", course.Code);
            command.Parameters.AddWithValue("$instructor", course.Instructor);
            command.Parameters.AddWithValue("$credits", course.Credits);
            command.Parameters.AddWithValue("$colorHex", course.ColorHex);

            // Use the generated ID when linking assignments to this course.
            course.Id = Convert.ToInt32(command.ExecuteScalar());
        }

        DateTime today = DateTime.Today;
        Assignment[] assignments =
        {
            new Assignment
            {
                Title = "Create the main form",
                Description = "Build the first Windows Forms screen.",
                CourseId = courses[0].Id,
                DueDate = today.AddDays(7),
                Priority = Priority.Medium,
                Category = Category.Project,
                Status = Status.Open,
                EstimatedHours = 3
            },
            new Assignment
            {
                Title = "Practice C# classes",
                Description = "Create simple classes with properties.",
                CourseId = courses[1].Id,
                DueDate = today.AddDays(3),
                Priority = Priority.High,
                Category = Category.Homework,
                Status = Status.InProgress,
                EstimatedHours = 2
            },
            new Assignment
            {
                Title = "Draw a database diagram",
                Description = "Identify the tables and their relationships.",
                CourseId = courses[2].Id,
                DueDate = today.AddDays(-1),
                Priority = Priority.Low,
                Category = Category.Homework,
                Status = Status.Completed,
                EstimatedHours = 1.5,
                CompletedDate = today.AddDays(-2)
            }
        };

        foreach (Assignment assignment in assignments)
        {
            using SqliteCommand command = connection.CreateCommand();
            command.Transaction = transaction;
            command.CommandText = """
                INSERT INTO Assignments (
                    Title, Description, CourseId, DueDate, Priority,
                    Category, Status, EstimatedHours, CompletedDate)
                VALUES (
                    $title, $description, $courseId, $dueDate, $priority,
                    $category, $status, $estimatedHours, $completedDate);
                SELECT last_insert_rowid();
                """;
            command.Parameters.AddWithValue("$title", assignment.Title);
            command.Parameters.AddWithValue("$description", assignment.Description);
            command.Parameters.AddWithValue("$courseId", assignment.CourseId);
            command.Parameters.AddWithValue("$dueDate", assignment.DueDate.ToString("O", CultureInfo.InvariantCulture));
            command.Parameters.AddWithValue("$priority", (int)assignment.Priority);
            command.Parameters.AddWithValue("$category", (int)assignment.Category);
            command.Parameters.AddWithValue("$status", (int)assignment.Status);
            command.Parameters.AddWithValue("$estimatedHours", assignment.EstimatedHours);

            // SQLite uses DBNull.Value for a missing completion date.
            object completedDate = DBNull.Value;
            if (assignment.CompletedDate.HasValue)
            {
                completedDate = assignment.CompletedDate.Value.ToString("O", CultureInfo.InvariantCulture);
            }

            command.Parameters.AddWithValue("$completedDate", completedDate);
            assignment.Id = Convert.ToInt32(command.ExecuteScalar());
        }

        string[] subTaskTitles = { "Add the main form", "Set the window title" };
        foreach (string title in subTaskTitles)
        {
            using SqliteCommand command = connection.CreateCommand();
            command.Transaction = transaction;
            command.CommandText = """
                INSERT INTO SubTasks (AssignmentId, Title, IsDone)
                VALUES ($assignmentId, $title, $isDone);
                """;
            command.Parameters.AddWithValue("$assignmentId", assignments[0].Id);
            command.Parameters.AddWithValue("$title", title);
            command.Parameters.AddWithValue("$isDone", 0);
            command.ExecuteNonQuery();
        }
    }
}
