using System.Globalization;
using Microsoft.Data.Sqlite;
using StudyTrack.Models;

namespace StudyTrack.Data;

/// <summary>
/// Saves assignments and reads them back as model objects.
/// </summary>
public class AssignmentRepository : IAssignmentRepository
{
    private readonly string databasePath;

    public AssignmentRepository() : this(DatabaseHelper.DatabaseFilePath) { }

    public AssignmentRepository(string databasePath)
    {
        this.databasePath = Path.GetFullPath(databasePath);
    }

    public int Add(Assignment assignment)
    {
        try
        {
            using SqliteConnection connection = DatabaseHelper.GetOpenConnection(databasePath);
            using SqliteCommand command = connection.CreateCommand();
            command.CommandText = """
                INSERT INTO Assignments (
                    Title, Description, CourseId, DueDate, Priority,
                    Category, Status, EstimatedHours, CompletedDate)
                VALUES (
                    $title, $description, $courseId, $dueDate, $priority,
                    $category, $status, $estimatedHours, $completedDate);
                SELECT last_insert_rowid();
                """;
            AddParameters(command, assignment);

            // Read the generated ID from the same connection that inserted the row.
            return Convert.ToInt32(command.ExecuteScalar());
        }
        catch (Exception exception)
        {
            throw new InvalidOperationException(
                $"Could not add the assignment. {exception.Message}", exception);
        }
    }

    public void Update(Assignment assignment)
    {
        try
        {
            using SqliteConnection connection = DatabaseHelper.GetOpenConnection(databasePath);
            using SqliteCommand command = connection.CreateCommand();
            command.CommandText = """
                UPDATE Assignments
                SET Title = $title,
                    Description = $description,
                    CourseId = $courseId,
                    DueDate = $dueDate,
                    Priority = $priority,
                    Category = $category,
                    Status = $status,
                    EstimatedHours = $estimatedHours,
                    CompletedDate = $completedDate
                WHERE Id = $id;
                """;
            AddParameters(command, assignment);
            command.Parameters.AddWithValue("$id", assignment.Id);
            command.ExecuteNonQuery();
        }
        catch (Exception exception)
        {
            throw new InvalidOperationException(
                $"Could not update the assignment. {exception.Message}", exception);
        }
    }

    public void Delete(int id)
    {
        try
        {
            using SqliteConnection connection = DatabaseHelper.GetOpenConnection(databasePath);
            using SqliteCommand command = connection.CreateCommand();
            command.CommandText = "DELETE FROM Assignments WHERE Id = $id;";
            command.Parameters.AddWithValue("$id", id);
            command.ExecuteNonQuery();
        }
        catch (Exception exception)
        {
            throw new InvalidOperationException(
                $"Could not delete assignment {id}. {exception.Message}", exception);
        }
    }

    public Assignment? GetById(int id)
    {
        return ReadAssignments(
            "SELECT * FROM Assignments WHERE Id = $id;",
            new SqliteParameter("$id", id)).FirstOrDefault();
    }

    public List<Assignment> GetAll()
    {
        return ReadAssignments("SELECT * FROM Assignments ORDER BY Id;");
    }

    public List<Assignment> GetByCourse(int courseId)
    {
        return ReadAssignments(
            "SELECT * FROM Assignments WHERE CourseId = $courseId ORDER BY Id;",
            new SqliteParameter("$courseId", courseId));
    }

    public List<Assignment> GetByStatus(Status status)
    {
        return ReadAssignments(
            "SELECT * FROM Assignments WHERE Status = $status ORDER BY Id;",
            new SqliteParameter("$status", (int)status));
    }

    public List<Assignment> Search(string text)
    {
        // Escape LIKE wildcards so the user's text is searched literally.
        string escapedText = text.Replace("\\", "\\\\").Replace("%", "\\%").Replace("_", "\\_");

        return ReadAssignments(
            """
            SELECT * FROM Assignments
            WHERE Title LIKE $text ESCAPE '\' OR Description LIKE $text ESCAPE '\'
            ORDER BY Id;
            """,
            new SqliteParameter("$text", $"%{escapedText}%"));
    }

    public List<Assignment> GetDueBetween(DateTime startDate, DateTime endDate)
    {
        // The first 27 characters of an "O" date contain the full clock time and seven
        // fractional digits. Ignore its optional time-zone suffix, just as DateTime comparisons do.
        return ReadAssignments(
            """
            SELECT * FROM Assignments
            WHERE substr(DueDate, 1, 27) >= $startDate
                AND substr(DueDate, 1, 27) <= $endDate
            ORDER BY Id;
            """,
            new SqliteParameter("$startDate", startDate.ToString("yyyy-MM-dd'T'HH:mm:ss.fffffff", CultureInfo.InvariantCulture)),
            new SqliteParameter("$endDate", endDate.ToString("yyyy-MM-dd'T'HH:mm:ss.fffffff", CultureInfo.InvariantCulture)));
    }

    private static void AddParameters(SqliteCommand command, Assignment assignment)
    {
        command.Parameters.AddWithValue("$title", assignment.Title);
        command.Parameters.AddWithValue("$description", assignment.Description);
        command.Parameters.AddWithValue("$courseId", assignment.CourseId);
        command.Parameters.AddWithValue("$dueDate", assignment.DueDate.ToString("O", CultureInfo.InvariantCulture));
        command.Parameters.AddWithValue("$priority", (int)assignment.Priority);
        command.Parameters.AddWithValue("$category", (int)assignment.Category);
        command.Parameters.AddWithValue("$status", (int)assignment.Status);
        command.Parameters.AddWithValue("$estimatedHours", assignment.EstimatedHours);

        object completedDate = DBNull.Value;
        if (assignment.CompletedDate.HasValue)
        {
            completedDate = assignment.CompletedDate.Value.ToString("O", CultureInfo.InvariantCulture);
        }

        command.Parameters.AddWithValue("$completedDate", completedDate);
    }

    private List<Assignment> ReadAssignments(string sql, params SqliteParameter[] parameters)
    {
        try
        {
            using SqliteConnection connection = DatabaseHelper.GetOpenConnection(databasePath);
            using SqliteCommand command = connection.CreateCommand();
            command.CommandText = sql;
            command.Parameters.AddRange(parameters);

            using SqliteDataReader reader = command.ExecuteReader();
            List<Assignment> assignments = new List<Assignment>();
            while (reader.Read())
            {
                assignments.Add(MapAssignment(reader));
            }

            return assignments;
        }
        catch (Exception exception)
        {
            throw new InvalidOperationException(
                $"Could not load assignments. {exception.Message}", exception);
        }
    }

    private static Assignment MapAssignment(SqliteDataReader reader)
    {
        int completedDateColumn = reader.GetOrdinal("CompletedDate");

        return new Assignment
        {
            Id = reader.GetInt32(reader.GetOrdinal("Id")),
            Title = reader.GetString(reader.GetOrdinal("Title")),
            Description = reader.GetString(reader.GetOrdinal("Description")),
            CourseId = reader.GetInt32(reader.GetOrdinal("CourseId")),
            DueDate = DateTime.ParseExact(reader.GetString(reader.GetOrdinal("DueDate")),
                "O", CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind),
            Priority = (Priority)reader.GetInt32(reader.GetOrdinal("Priority")),
            Category = (Category)reader.GetInt32(reader.GetOrdinal("Category")),
            Status = (Status)reader.GetInt32(reader.GetOrdinal("Status")),
            EstimatedHours = reader.GetDouble(reader.GetOrdinal("EstimatedHours")),
            CompletedDate = reader.IsDBNull(completedDateColumn)
                ? null
                : DateTime.ParseExact(reader.GetString(completedDateColumn),
                    "O", CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind)
        };
    }
}
