using Microsoft.Data.Sqlite;
using StudyTrack.Models;

namespace StudyTrack.Data;

/// <summary>
/// Saves and loads course records using SQLite.
/// </summary>
public class CourseRepository : ICourseRepository
{
    private readonly string databasePath;

    public CourseRepository() : this(DatabaseHelper.DatabaseFilePath) { }

    public CourseRepository(string databasePath)
    {
        this.databasePath = Path.GetFullPath(databasePath);
    }

    public int Add(Course course)
    {
        try
        {
            using SqliteConnection connection = DatabaseHelper.GetOpenConnection(databasePath);
            using SqliteCommand command = connection.CreateCommand();
            command.CommandText = """
                INSERT INTO Courses (Name, Code, Instructor, Credits, ColorHex)
                VALUES ($name, $code, $instructor, $credits, $colorHex);
                SELECT last_insert_rowid();
                """;
            AddParameters(command, course);

            // Read the generated ID from the same connection that inserted the row.
            return Convert.ToInt32(command.ExecuteScalar());
        }
        catch (Exception exception)
        {
            throw new InvalidOperationException(
                $"Could not add the course. {exception.Message}", exception);
        }
    }

    public void Update(Course course)
    {
        try
        {
            using SqliteConnection connection = DatabaseHelper.GetOpenConnection(databasePath);
            using SqliteCommand command = connection.CreateCommand();
            command.CommandText = """
                UPDATE Courses
                SET Name = $name, Code = $code, Instructor = $instructor,
                    Credits = $credits, ColorHex = $colorHex
                WHERE Id = $id;
                """;
            AddParameters(command, course);
            command.Parameters.AddWithValue("$id", course.Id);
            command.ExecuteNonQuery();
        }
        catch (Exception exception)
        {
            throw new InvalidOperationException(
                $"Could not update the course. {exception.Message}", exception);
        }
    }

    public void Delete(int id)
    {
        try
        {
            using SqliteConnection connection = DatabaseHelper.GetOpenConnection(databasePath);
            using SqliteCommand command = connection.CreateCommand();
            command.CommandText = "DELETE FROM Courses WHERE Id = $id;";
            command.Parameters.AddWithValue("$id", id);
            command.ExecuteNonQuery();
        }
        catch (Exception exception)
        {
            throw new InvalidOperationException(
                $"Could not delete course {id}. {exception.Message}", exception);
        }
    }

    public Course? GetById(int id)
    {
        return ReadItems(
            "SELECT * FROM Courses WHERE Id = $id;",
            new SqliteParameter("$id", id)).FirstOrDefault();
    }

    public List<Course> GetAll()
    {
        return ReadItems("SELECT * FROM Courses ORDER BY Id;");
    }

    // Reuse parameter binding so Add and Update save the same course fields.
    private static void AddParameters(SqliteCommand command, Course course)
    {
        command.Parameters.AddWithValue("$name", course.Name);
        command.Parameters.AddWithValue("$code", course.Code);
        command.Parameters.AddWithValue("$instructor", course.Instructor);
        command.Parameters.AddWithValue("$credits", course.Credits);
        command.Parameters.AddWithValue("$colorHex", course.ColorHex);
    }

    private List<Course> ReadItems(string sql, params SqliteParameter[] parameters)
    {
        try
        {
            using SqliteConnection connection = DatabaseHelper.GetOpenConnection(databasePath);
            using SqliteCommand command = connection.CreateCommand();
            command.CommandText = sql;
            command.Parameters.AddRange(parameters);

            using SqliteDataReader reader = command.ExecuteReader();
            List<Course> courses = new List<Course>();
            while (reader.Read())
            {
                courses.Add(MapCourse(reader));
            }

            return courses;
        }
        catch (Exception exception)
        {
            throw new InvalidOperationException(
                $"Could not load courses. {exception.Message}", exception);
        }
    }

    private static Course MapCourse(SqliteDataReader reader)
    {
        return new Course
        {
            Id = reader.GetInt32(reader.GetOrdinal("Id")),
            Name = reader.GetString(reader.GetOrdinal("Name")),
            Code = reader.GetString(reader.GetOrdinal("Code")),
            Instructor = reader.GetString(reader.GetOrdinal("Instructor")),
            Credits = reader.GetInt32(reader.GetOrdinal("Credits")),
            ColorHex = reader.GetString(reader.GetOrdinal("ColorHex"))
        };
    }
}
