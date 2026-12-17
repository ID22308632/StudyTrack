using Microsoft.Data.Sqlite;
using StudyTrack.Data;
using StudyTrack.Models;

namespace StudyTrack.Tests;

public class SqliteIntegrationTests : IDisposable
{
    private readonly DirectoryInfo folder = Directory.CreateTempSubdirectory("StudyTrackSqliteTests-");
    private readonly string path;
    private readonly CourseRepository courses;
    private readonly AssignmentRepository assignments;
    private readonly SubTaskRepository subTasks;
    private readonly GradeRepository grades;
    private readonly StudySessionRepository sessions;
    private static readonly DateTime Start = new DateTime(2026, 1, 2, 12, 30, 45).AddTicks(1234567);

    public SqliteIntegrationTests()
    {
        // Every repository in this test uses the same disposable database.
        path = Path.Combine(folder.FullName, "data", "studytrack.db");
        courses = new CourseRepository(path);
        assignments = new AssignmentRepository(path);
        subTasks = new SubTaskRepository(path);
        grades = new GradeRepository(path);
        sessions = new StudySessionRepository(path);
    }

    public void Dispose()
    {
        // Release this database's pooled Windows file handles before deleting it.
        if (File.Exists(path))
        {
            using var connection = DatabaseHelper.GetOpenConnection(path);
            SqliteConnection.ClearPool(connection);
        }
        folder.Delete(recursive: true);
    }

    private int AddCourse(string name = "Databases") =>
        courses.Add(new Course { Name = name, Code = "DB", Instructor = "Dr Lee", Credits = 3, ColorHex = "#112233" });

    private int AddAssignment(int courseId) => assignments.Add(new Assignment
    {
        CourseId = courseId, Title = "Lab", DueDate = Start, Priority = Priority.High,
        Status = Status.InProgress, Category = Category.Project, EstimatedHours = 2.75
    });

    private int AddSubTask(int assignmentId) =>
        subTasks.Add(new SubTask { AssignmentId = assignmentId, Title = "Read notes" });

    private int AddGrade(int courseId) => grades.Add(new GradeItem
    {
        CourseId = courseId, Name = "Quiz", ScoreObtained = 7.5, MaxScore = 10, WeightPercent = 12.5
    });

    private int AddSession(int courseId) =>
        sessions.Add(new StudySession { CourseId = courseId, StartTime = Start, DurationMinutes = 25 });

    [Fact]
    public void Initialize_CreatesDatabaseAndSeedsLinkedRecordsOnlyOnce()
    {
        Assert.False(File.Exists(path));
        DatabaseHelper.Initialize(path);

        Assert.True(File.Exists(path));
        Assert.True(DatabaseHelper.IsValidBackup(path));
        var originalCourses = courses.GetAll();
        var originalTasks = assignments.GetAll();
        var originalSteps = subTasks.GetAll();
        Assert.NotEmpty(originalCourses);
        Assert.NotEmpty(originalTasks);
        Assert.NotEmpty(originalSteps);
        Assert.All(originalTasks, task => Assert.Contains(originalCourses, c => c.Id == task.CourseId));
        Assert.All(originalSteps, step => Assert.Contains(originalTasks, a => a.Id == step.AssignmentId));
        int custom = AddCourse("Keep me");

        DatabaseHelper.Initialize(path);

        Assert.Equal(originalCourses.Count + 1, courses.GetAll().Count);
        Assert.Equal("Keep me", courses.GetById(custom)!.Name);
        Assert.Equal(originalTasks.Count, assignments.GetAll().Count);
        Assert.Equal(originalSteps.Count, subTasks.GetAll().Count);
    }

    [Fact]
    public void ForeignKeys_EnabledOnTwoIndependentConnections()
    {
        DatabaseHelper.Initialize(path);
        using var first = DatabaseHelper.GetOpenConnection(path);
        using var second = DatabaseHelper.GetOpenConnection(path);

        foreach (var connection in new[] { first, second })
        {
            Assert.Equal(path, connection.DataSource);
            using var command = connection.CreateCommand();
            command.CommandText = "PRAGMA foreign_keys;";
            Assert.Equal(1L, command.ExecuteScalar());
            command.CommandText = "PRAGMA foreign_key_check;";
            Assert.Null(command.ExecuteScalar());
        }
    }

    [Fact]
    public void Course_RoundTripsQuotedTextUpdatesAndDeletes()
    {
        DatabaseHelper.Initialize(path);
        int id = AddCourse("O'Brien's SQL");
        var course = courses.GetById(id)!;
        Assert.Equal("O'Brien's SQL", course.Name);

        course.Name = "Networks";
        course.Code = "NET";
        course.Instructor = "Dr Chen";
        course.Credits = 5;
        course.ColorHex = "#ABCDEF";
        courses.Update(course);

        var saved = Assert.Single(courses.GetAll(), c => c.Id == id);
        Assert.Equal(("Networks", "NET", "Dr Chen", 5, "#ABCDEF"),
            (saved.Name, saved.Code, saved.Instructor, saved.Credits, saved.ColorHex));
        courses.Delete(id);
        Assert.Null(courses.GetById(id));
    }

    [Fact]
    public void Assignment_PreservesTimestampsEnumsHoursAndNullableCompletion()
    {
        DatabaseHelper.Initialize(path);
        int courseId = AddCourse();
        int id = AddAssignment(courseId);
        var task = assignments.GetById(id)!;
        Assert.Equal(Start, task.DueDate);
        Assert.Equal((Priority.High, Category.Project, Status.InProgress, 2.75),
            (task.Priority, task.Category, task.Status, task.EstimatedHours));
        Assert.Null(task.CompletedDate);

        task.Status = Status.Completed;
        task.CompletedDate = Start.AddMinutes(-5);
        task.Description = "It's done";
        assignments.Update(task);

        var saved = Assert.Single(assignments.GetByCourse(courseId));
        Assert.Equal(Status.Completed, saved.Status);
        Assert.Equal(task.CompletedDate, saved.CompletedDate);
        Assert.Equal(task.Description, saved.Description);
        assignments.Delete(id);
        Assert.Null(assignments.GetById(id));
    }

    [Fact]
    public void SubTask_PersistsCheckedStateAndDeletesWithoutRemovingParent()
    {
        DatabaseHelper.Initialize(path);
        int parent = AddAssignment(AddCourse());
        int id = AddSubTask(parent);
        var step = subTasks.GetById(id)!;
        Assert.False(step.IsDone);
        step.IsDone = true;
        subTasks.Update(step);

        Assert.True(Assert.Single(subTasks.GetByAssignment(parent)).IsDone);
        subTasks.Delete(id);
        Assert.Null(subTasks.GetById(id));
        Assert.NotNull(assignments.GetById(parent));
    }

    [Fact]
    public void Grade_PreservesFractionalScoresUpdatesAndDeletes()
    {
        DatabaseHelper.Initialize(path);
        int courseId = AddCourse();
        int id = AddGrade(courseId);
        var grade = grades.GetById(id)!;
        Assert.Equal((7.5, 10.0, 12.5), (grade.ScoreObtained, grade.MaxScore, grade.WeightPercent));
        grade.ScoreObtained = 9.25;
        grades.Update(grade);

        Assert.Equal(9.25, Assert.Single(grades.GetByCourse(courseId)).ScoreObtained);
        grades.Delete(id);
        Assert.Null(grades.GetById(id));
    }

    [Fact]
    public void Session_PreservesStartTimeUpdatesDurationAndDeletes()
    {
        DatabaseHelper.Initialize(path);
        int courseId = AddCourse();
        int id = AddSession(courseId);
        var session = sessions.GetById(id)!;
        Assert.Equal(Start, session.StartTime);
        session.DurationMinutes = 45;
        sessions.Update(session);

        Assert.Equal(45, Assert.Single(sessions.GetByCourse(courseId)).DurationMinutes);
        sessions.Delete(id);
        Assert.Null(sessions.GetById(id));
    }

    // Repositories wrap SQLite errors. Check the specific foreign-key constraint code.
    private static void AssertForeignKeyFailure(Action write)
    {
        var error = Assert.Throws<InvalidOperationException>(write);
        var sqlite = Assert.IsType<SqliteException>(error.InnerException);
        Assert.Equal(787, sqlite.SqliteExtendedErrorCode);
    }

    [Fact]
    public void AllChildTables_RejectMissingParentIds()
    {
        DatabaseHelper.Initialize(path);

        AssertForeignKeyFailure(() => AddAssignment(-1));
        AssertForeignKeyFailure(() => AddSubTask(-1));
        AssertForeignKeyFailure(() => AddGrade(-1));
        AssertForeignKeyFailure(() => AddSession(-1));
    }

    [Fact]
    public void InvalidUpdate_PreservesOriginalCourseLink()
    {
        DatabaseHelper.Initialize(path);
        int courseId = AddCourse();
        int id = AddAssignment(courseId);
        var task = assignments.GetById(id)!;
        task.CourseId = -1;

        AssertForeignKeyFailure(() => assignments.Update(task));

        Assert.Equal(courseId, assignments.GetById(id)!.CourseId);
    }

    [Fact]
    public void DeleteAssignment_CascadesOnlyToItsOwnSubTasks()
    {
        DatabaseHelper.Initialize(path);
        int courseId = AddCourse();
        int remove = AddAssignment(courseId);
        int keep = AddAssignment(courseId);
        int step = AddSubTask(remove);
        int other = AddSubTask(keep);

        assignments.Delete(remove);

        Assert.Null(subTasks.GetById(step));
        Assert.NotNull(subTasks.GetById(other));
        Assert.NotNull(assignments.GetById(keep));
        Assert.NotNull(courses.GetById(courseId));
    }

    [Fact]
    public void DeleteCourse_CascadesAcrossBothLevelsAndPreservesUnrelatedData()
    {
        DatabaseHelper.Initialize(path);
        int remove = AddCourse();
        int task = AddAssignment(remove);
        int step = AddSubTask(task);
        int grade = AddGrade(remove);
        int session = AddSession(remove);
        int keep = AddCourse();
        int otherTask = AddAssignment(keep);
        int otherStep = AddSubTask(otherTask);
        int otherGrade = AddGrade(keep);
        int otherSession = AddSession(keep);

        courses.Delete(remove);

        Assert.Null(courses.GetById(remove));
        Assert.Null(assignments.GetById(task));
        Assert.Null(subTasks.GetById(step));
        Assert.Null(grades.GetById(grade));
        Assert.Null(sessions.GetById(session));
        Assert.NotNull(courses.GetById(keep));
        Assert.NotNull(assignments.GetById(otherTask));
        Assert.NotNull(subTasks.GetById(otherStep));
        Assert.NotNull(grades.GetById(otherGrade));
        Assert.NotNull(sessions.GetById(otherSession));
    }
}
