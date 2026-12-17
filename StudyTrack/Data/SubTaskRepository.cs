using Microsoft.Data.Sqlite;
using StudyTrack.Models;

namespace StudyTrack.Data;

/// <summary>
/// Saves and loads the smaller tasks that belong to an assignment.
/// </summary>
public class SubTaskRepository : ISubTaskRepository
{
    private readonly string databasePath;

    public SubTaskRepository() : this(DatabaseHelper.DatabaseFilePath) { }

    public SubTaskRepository(string databasePath)
    {
        this.databasePath = Path.GetFullPath(databasePath);
    }

    public int Add(SubTask subTask)
    {
        try
        {
            using SqliteConnection connection = DatabaseHelper.GetOpenConnection(databasePath);
            using SqliteCommand command = connection.CreateCommand();
            command.CommandText = """
                INSERT INTO SubTasks (AssignmentId, Title, IsDone)
                VALUES ($assignmentId, $title, $isDone);
                SELECT last_insert_rowid();
                """;
            AddParameters(command, subTask);

            // Read the generated ID using the same connection as the insert.
            return Convert.ToInt32(command.ExecuteScalar());
        }
        catch (Exception exception)
        {
            throw new InvalidOperationException(
                $"Could not add the subtask. {exception.Message}", exception);
        }
    }

    public void Update(SubTask subTask)
    {
        try
        {
            using SqliteConnection connection = DatabaseHelper.GetOpenConnection(databasePath);
            using SqliteCommand command = connection.CreateCommand();
            command.CommandText = """
                UPDATE SubTasks
                SET AssignmentId = $assignmentId, Title = $title, IsDone = $isDone
                WHERE Id = $id;
                """;
            AddParameters(command, subTask);
            command.Parameters.AddWithValue("$id", subTask.Id);
            command.ExecuteNonQuery();
        }
        catch (Exception exception)
        {
            throw new InvalidOperationException(
                $"Could not update the subtask. {exception.Message}", exception);
        }
    }

    public void Delete(int id)
    {
        try
        {
            using SqliteConnection connection = DatabaseHelper.GetOpenConnection(databasePath);
            using SqliteCommand command = connection.CreateCommand();
            command.CommandText = "DELETE FROM SubTasks WHERE Id = $id;";
            command.Parameters.AddWithValue("$id", id);
            command.ExecuteNonQuery();
        }
        catch (Exception exception)
        {
            throw new InvalidOperationException(
                $"Could not delete subtask {id}. {exception.Message}", exception);
        }
    }

    public SubTask? GetById(int id)
    {
        // FirstOrDefault returns null when no subtask has this ID.
        return ReadSubTasks(
            "SELECT Id, AssignmentId, Title, IsDone FROM SubTasks WHERE Id = $id;",
            new SqliteParameter("$id", id)).FirstOrDefault();
    }

    public List<SubTask> GetAll()
    {
        return ReadSubTasks(
            "SELECT Id, AssignmentId, Title, IsDone FROM SubTasks ORDER BY Id;");
    }

    public List<SubTask> GetByAssignment(int assignmentId)
    {
        return ReadSubTasks(
            "SELECT Id, AssignmentId, Title, IsDone FROM SubTasks WHERE AssignmentId = $assignmentId ORDER BY Id;",
            new SqliteParameter("$assignmentId", assignmentId));
    }

    private static void AddParameters(SqliteCommand command, SubTask subTask)
    {
        command.Parameters.AddWithValue("$assignmentId", subTask.AssignmentId);
        command.Parameters.AddWithValue("$title", subTask.Title);

        // SQLite stores a boolean as 0 (false) or 1 (true).
        command.Parameters.AddWithValue("$isDone", subTask.IsDone ? 1 : 0);
    }

    private List<SubTask> ReadSubTasks(string sql, params SqliteParameter[] parameters)
    {
        try
        {
            using SqliteConnection connection = DatabaseHelper.GetOpenConnection(databasePath);
            using SqliteCommand command = connection.CreateCommand();
            command.CommandText = sql;
            command.Parameters.AddRange(parameters);

            using SqliteDataReader reader = command.ExecuteReader();
            List<SubTask> subTasks = new List<SubTask>();

            while (reader.Read())
            {
                subTasks.Add(new SubTask
                {
                    Id = reader.GetInt32(0),
                    AssignmentId = reader.GetInt32(1),
                    Title = reader.GetString(2),
                    IsDone = reader.GetInt32(3) != 0
                });
            }

            return subTasks;
        }
        catch (Exception exception)
        {
            throw new InvalidOperationException(
                $"Could not load subtasks. {exception.Message}", exception);
        }
    }
}
