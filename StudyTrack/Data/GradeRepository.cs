using Microsoft.Data.Sqlite;
using StudyTrack.Models;

namespace StudyTrack.Data;

/// <summary>
/// Saves and loads grade items without calculating course grades.
/// </summary>
public class GradeRepository : IGradeRepository
{
    private readonly string databasePath;

    public GradeRepository() : this(DatabaseHelper.DatabaseFilePath) { }

    public GradeRepository(string databasePath)
    {
        this.databasePath = Path.GetFullPath(databasePath);
    }

    public int Add(GradeItem gradeItem)
    {
        try
        {
            using SqliteConnection connection = DatabaseHelper.GetOpenConnection(databasePath);
            using SqliteCommand command = connection.CreateCommand();
            command.CommandText = """
                INSERT INTO GradeItems (CourseId, Name, ScoreObtained, MaxScore, WeightPercent)
                VALUES ($courseId, $name, $scoreObtained, $maxScore, $weightPercent);
                SELECT last_insert_rowid();
                """;
            AddParameters(command, gradeItem);

            // Read the generated ID from the connection that inserted this grade item.
            return Convert.ToInt32(command.ExecuteScalar());
        }
        catch (Exception exception)
        {
            throw new InvalidOperationException(
                $"Could not add the grade item. {exception.Message}", exception);
        }
    }

    public void Update(GradeItem gradeItem)
    {
        try
        {
            using SqliteConnection connection = DatabaseHelper.GetOpenConnection(databasePath);
            using SqliteCommand command = connection.CreateCommand();
            command.CommandText = """
                UPDATE GradeItems
                SET CourseId = $courseId, Name = $name, ScoreObtained = $scoreObtained,
                    MaxScore = $maxScore, WeightPercent = $weightPercent
                WHERE Id = $id;
                """;
            AddParameters(command, gradeItem);
            command.Parameters.AddWithValue("$id", gradeItem.Id);
            command.ExecuteNonQuery();
        }
        catch (Exception exception)
        {
            throw new InvalidOperationException(
                $"Could not update the grade item. {exception.Message}", exception);
        }
    }

    public void Delete(int id)
    {
        try
        {
            using SqliteConnection connection = DatabaseHelper.GetOpenConnection(databasePath);
            using SqliteCommand command = connection.CreateCommand();
            command.CommandText = "DELETE FROM GradeItems WHERE Id = $id;";
            command.Parameters.AddWithValue("$id", id);
            command.ExecuteNonQuery();
        }
        catch (Exception exception)
        {
            throw new InvalidOperationException(
                $"Could not delete grade item {id}. {exception.Message}", exception);
        }
    }

    public GradeItem? GetById(int id)
    {
        return ReadItems(
            "SELECT * FROM GradeItems WHERE Id = $id;",
            new SqliteParameter("$id", id)).FirstOrDefault();
    }

    public List<GradeItem> GetAll()
    {
        return ReadItems("SELECT * FROM GradeItems ORDER BY Id;");
    }

    public List<GradeItem> GetByCourse(int courseId)
    {
        return ReadItems(
            "SELECT * FROM GradeItems WHERE CourseId = $courseId ORDER BY Id;",
            new SqliteParameter("$courseId", courseId));
    }

    private static void AddParameters(SqliteCommand command, GradeItem gradeItem)
    {
        command.Parameters.AddWithValue("$courseId", gradeItem.CourseId);
        command.Parameters.AddWithValue("$name", gradeItem.Name);
        command.Parameters.AddWithValue("$scoreObtained", gradeItem.ScoreObtained);
        command.Parameters.AddWithValue("$maxScore", gradeItem.MaxScore);
        command.Parameters.AddWithValue("$weightPercent", gradeItem.WeightPercent);
    }

    private List<GradeItem> ReadItems(string sql, params SqliteParameter[] parameters)
    {
        try
        {
            using SqliteConnection connection = DatabaseHelper.GetOpenConnection(databasePath);
            using SqliteCommand command = connection.CreateCommand();
            command.CommandText = sql;
            command.Parameters.AddRange(parameters);

            using SqliteDataReader reader = command.ExecuteReader();
            List<GradeItem> gradeItems = new List<GradeItem>();
            while (reader.Read())
            {
                gradeItems.Add(MapGradeItem(reader));
            }

            return gradeItems;
        }
        catch (Exception exception)
        {
            throw new InvalidOperationException(
                $"Could not load grade items. {exception.Message}", exception);
        }
    }

    private static GradeItem MapGradeItem(SqliteDataReader reader)
    {
        return new GradeItem
        {
            Id = reader.GetInt32(reader.GetOrdinal("Id")),
            CourseId = reader.GetInt32(reader.GetOrdinal("CourseId")),
            Name = reader.GetString(reader.GetOrdinal("Name")),
            ScoreObtained = reader.GetDouble(reader.GetOrdinal("ScoreObtained")),
            MaxScore = reader.GetDouble(reader.GetOrdinal("MaxScore")),
            WeightPercent = reader.GetDouble(reader.GetOrdinal("WeightPercent"))
        };
    }
}
