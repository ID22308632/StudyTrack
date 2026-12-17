using System.Globalization;
using Microsoft.Data.Sqlite;
using StudyTrack.Models;

namespace StudyTrack.Data;

/// <summary>
/// Saves and loads study sessions using SQLite.
/// </summary>
public class StudySessionRepository : IStudySessionRepository
{
    private readonly string databasePath;

    public StudySessionRepository() : this(DatabaseHelper.DatabaseFilePath) { }

    public StudySessionRepository(string databasePath)
    {
        this.databasePath = Path.GetFullPath(databasePath);
    }

    public int Add(StudySession studySession)
    {
        try
        {
            using SqliteConnection connection = DatabaseHelper.GetOpenConnection(databasePath);
            using SqliteCommand command = connection.CreateCommand();
            command.CommandText = """
                INSERT INTO StudySessions (CourseId, StartTime, DurationMinutes)
                VALUES ($courseId, $startTime, $durationMinutes);
                SELECT last_insert_rowid();
                """;
            AddParameters(command, studySession);

            // Read the generated ID from the same connection used for the insert.
            return Convert.ToInt32(command.ExecuteScalar());
        }
        catch (Exception exception)
        {
            throw new InvalidOperationException(
                $"Could not add the study session. {exception.Message}", exception);
        }
    }

    public void Update(StudySession studySession)
    {
        try
        {
            using SqliteConnection connection = DatabaseHelper.GetOpenConnection(databasePath);
            using SqliteCommand command = connection.CreateCommand();
            command.CommandText = """
                UPDATE StudySessions
                SET CourseId = $courseId, StartTime = $startTime, DurationMinutes = $durationMinutes
                WHERE Id = $id;
                """;
            AddParameters(command, studySession);
            command.Parameters.AddWithValue("$id", studySession.Id);
            command.ExecuteNonQuery();
        }
        catch (Exception exception)
        {
            throw new InvalidOperationException(
                $"Could not update the study session. {exception.Message}", exception);
        }
    }

    public void Delete(int id)
    {
        try
        {
            using SqliteConnection connection = DatabaseHelper.GetOpenConnection(databasePath);
            using SqliteCommand command = connection.CreateCommand();
            command.CommandText = "DELETE FROM StudySessions WHERE Id = $id;";
            command.Parameters.AddWithValue("$id", id);
            command.ExecuteNonQuery();
        }
        catch (Exception exception)
        {
            throw new InvalidOperationException(
                $"Could not delete study session {id}. {exception.Message}", exception);
        }
    }

    public StudySession? GetById(int id)
    {
        return ReadStudySessions(
            "SELECT Id, CourseId, StartTime, DurationMinutes FROM StudySessions WHERE Id = $id;",
            new SqliteParameter("$id", id)).FirstOrDefault();
    }

    public List<StudySession> GetAll()
    {
        return ReadStudySessions(
            "SELECT Id, CourseId, StartTime, DurationMinutes FROM StudySessions ORDER BY Id;");
    }

    public List<StudySession> GetByCourse(int courseId)
    {
        return ReadStudySessions(
            "SELECT Id, CourseId, StartTime, DurationMinutes FROM StudySessions WHERE CourseId = $courseId ORDER BY Id;",
            new SqliteParameter("$courseId", courseId));
    }

    public List<StudySession> GetBetween(DateTime startDate, DateTime endDate)
    {
        // The first 27 characters of "O" contain the date/time and all seven fractional digits.
        // Ignore the optional timezone suffix, matching DateTime's clock-time comparisons.
        return ReadStudySessions(
            """
            SELECT Id, CourseId, StartTime, DurationMinutes
            FROM StudySessions
            WHERE substr(StartTime, 1, 27) >= $startDate
                AND substr(StartTime, 1, 27) <= $endDate
            ORDER BY Id;
            """,
            new SqliteParameter("$startDate", startDate.ToString("yyyy-MM-dd'T'HH:mm:ss.fffffff", CultureInfo.InvariantCulture)),
            new SqliteParameter("$endDate", endDate.ToString("yyyy-MM-dd'T'HH:mm:ss.fffffff", CultureInfo.InvariantCulture)));
    }

    private static void AddParameters(SqliteCommand command, StudySession studySession)
    {
        command.Parameters.AddWithValue("$courseId", studySession.CourseId);
        command.Parameters.AddWithValue("$startTime", studySession.StartTime.ToString("O", CultureInfo.InvariantCulture));
        command.Parameters.AddWithValue("$durationMinutes", studySession.DurationMinutes);
    }

    private List<StudySession> ReadStudySessions(string sql, params SqliteParameter[] parameters)
    {
        try
        {
            using SqliteConnection connection = DatabaseHelper.GetOpenConnection(databasePath);
            using SqliteCommand command = connection.CreateCommand();
            command.CommandText = sql;
            command.Parameters.AddRange(parameters);

            using SqliteDataReader reader = command.ExecuteReader();
            List<StudySession> studySessions = new List<StudySession>();
            while (reader.Read())
            {
                studySessions.Add(new StudySession
                {
                    Id = reader.GetInt32(0),
                    CourseId = reader.GetInt32(1),
                    StartTime = DateTime.ParseExact(
                        reader.GetString(2), "O", CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind),
                    DurationMinutes = reader.GetInt32(3)
                });
            }

            return studySessions;
        }
        catch (Exception exception)
        {
            throw new InvalidOperationException(
                $"Could not load study sessions. {exception.Message}", exception);
        }
    }
}
