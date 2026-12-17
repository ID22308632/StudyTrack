using System.Globalization;
using System.Text;
using StudyTrack.Models;
using StudyTrack.Services;
using StudyTrack.Tests.Fakes;

namespace StudyTrack.Tests;

public class DataTransferServiceTests : IDisposable
{
    private const string Header = "Title,Course,DueDate,Priority,Category,Status,EstimatedHours,Description";
    private const string Valid = "Lab,Math,2001-01-02 12:30,Medium,Homework,Open,1.5,Notes";
    private readonly DirectoryInfo folder = Directory.CreateTempSubdirectory("StudyTrackCsvTests-");
    private readonly string path;
    private readonly FakeCourseRepository courses = new();
    private readonly FakeAssignmentRepository assignments;
    private readonly DataTransferService service;
    private readonly int mathId;

    public DataTransferServiceTests()
    {
        path = Path.Combine(folder.FullName, "assignments.csv");
        var subTasks = new FakeSubTaskRepository();
        assignments = new FakeAssignmentRepository(subTasks);
        mathId = courses.Add(new Course { Name = "Math" });
        service = new DataTransferService(
            new AssignmentService(assignments, courses, subTasks), new CourseService(courses));
    }

    public void Dispose() => folder.Delete(recursive: true);

    private ImportResult Import(string contents)
    {
        File.WriteAllText(path, contents);
        return service.ImportAssignmentsFromCsv(path);
    }

    private Assignment ImportOne(string contents)
    {
        var result = Import(contents);
        Assert.Empty(result.Messages);
        Assert.Equal(1, result.ImportedCount);
        Assert.Equal(0, result.SkippedCount);
        return Assert.Single(assignments.GetAll());
    }

    private Assignment Sample() => new Assignment
    {
        CourseId = mathId,
        Title = "R\u00e9sum\u00e9, \"A\"",
        DueDate = new DateTime(2001, 1, 2, 12, 30, 0),
        Priority = Priority.High,
        Category = Category.Project,
        Status = Status.InProgress,
        EstimatedHours = 1.75,
        Description = "First line\r\nSecond, \"quoted\" line"
    };

    [Fact]
    public void Export_WritesUtf8BomExactHeadersAndEscapedFieldsUnderCommaDecimalCulture()
    {
        assignments.Add(Sample());
        var previous = CultureInfo.CurrentCulture;
        try
        {
            CultureInfo.CurrentCulture = new CultureInfo("de-DE", false);
            service.ExportAssignmentsToCsv(path);
        }
        finally
        {
            CultureInfo.CurrentCulture = previous;
        }

        string expected = "\uFEFF" + Header + "\r\n" +
            "\"R\u00e9sum\u00e9, \"\"A\"\"\",Math,2001-01-02 12:30,High,Project,InProgress,1.75," +
            "\"First line\r\nSecond, \"\"quoted\"\" line\"\r\n";
        Assert.Equal(Encoding.UTF8.GetBytes(expected), File.ReadAllBytes(path));
    }

    [Fact]
    public void RoundTrip_PreservesMultilineTextAndResolvesQuotedCourseByName()
    {
        var task = Sample();
        task.CourseId = courses.Add(new Course { Name = "Art, Design" });
        int originalId = assignments.Add(task);
        service.ExportAssignmentsToCsv(path);
        assignments.Delete(originalId);
        courses.Delete(task.CourseId);
        int replacementId = courses.Add(new Course { Name = "Art, Design" });

        var result = service.ImportAssignmentsFromCsv(path);

        Assert.Empty(result.Messages);
        Assert.Equal(1, result.ImportedCount);
        var saved = Assert.Single(assignments.GetAll());
        Assert.Equal(replacementId, saved.CourseId);
        Assert.Equal(task.Title, saved.Title);
        Assert.Equal(task.Description, saved.Description);
        Assert.Equal(task.DueDate, saved.DueDate);
        Assert.Equal(task.EstimatedHours, saved.EstimatedHours);
        Assert.Equal((task.Priority, task.Category, task.Status), (saved.Priority, saved.Category, saved.Status));
    }

    [Theory]
    [InlineData(59, 0)]
    [InlineData(0, 1)]
    [InlineData(12, 1234567)]
    public void RoundTrip_PreservesDeadlineSecondsAndFractionalTicks(int seconds, int extraTicks)
    {
        var task = Sample();
        task.DueDate = new DateTime(2001, 1, 2, 12, 30, seconds).AddTicks(extraTicks);
        int id = assignments.Add(task);
        service.ExportAssignmentsToCsv(path);
        assignments.Delete(id);

        var result = service.ImportAssignmentsFromCsv(path);

        Assert.Equal(1, result.ImportedCount);
        Assert.Equal(task.DueDate, Assert.Single(assignments.GetAll()).DueDate);
    }

    [Fact]
    public void Import_ReorderedMixedCaseHeadersAndEnumNamesIgnoreExtraColumn()
    {
        var saved = ImportOne(" STATUS ,category,Priority,DESCRIPTION,title,course,EstimatedHours,dueDATE,Extra\n" +
            " inprogress ,qUiZ,LOW,Details,Test, mATH ,2,2001-01-02,ignore");

        Assert.Equal("Test", saved.Title);
        Assert.Equal("Details", saved.Description);
        Assert.Equal(mathId, saved.CourseId);
        Assert.Equal((Status.InProgress, Category.Quiz, Priority.Low), (saved.Status, saved.Category, saved.Priority));
    }

    [Theory]
    [InlineData("Title,Course", "Missing columns: DueDate, Priority, Category, Status, EstimatedHours, Description")]
    [InlineData(Header + ",title", "Duplicate column 'title'")]
    public void InvalidHeader_SkipsAllRecordsWithOneHeaderError(string header, string error)
    {
        var result = Import($"{header}\n{Valid}\n{Valid}");

        Assert.Equal((0, 2), (result.ImportedCount, result.SkippedCount));
        Assert.Contains(error, Assert.Single(result.Messages));
        Assert.Equal(0, assignments.AddAttempts);
    }

    [Fact]
    public void EmptyFileAndHeaderOnlyExportHaveDifferentImportResults()
    {
        var empty = Import("");
        Assert.Equal((0, 0), (empty.ImportedCount, empty.SkippedCount));
        Assert.Equal("The CSV file is empty.", Assert.Single(empty.Messages));

        service.ExportAssignmentsToCsv(path);
        Assert.Equal(Header + "\r\n", File.ReadAllText(path));
        var headerOnly = service.ImportAssignmentsFromCsv(path);
        Assert.Equal((0, 0), (headerOnly.ImportedCount, headerOnly.SkippedCount));
        Assert.Empty(headerOnly.Messages);
    }

    [Fact]
    public void PartialImport_ReportsLogicalRowNumbersAndContinuesAfterMalformedRows()
    {
        string csv = Header + "\n" + Valid.Replace("Notes", "\"line one\nline two\"") +
            "\nshort,row\n" + Valid + ",extra\nbad\"quote\n\"title\"oops\n" +
            Valid.Replace("Lab", "Last") + "\n\"unterminated";

        var result = Import(csv);

        Assert.Equal((2, 5), (result.ImportedCount, result.SkippedCount));
        Assert.Equal(new[] { "Lab", "Last" }, assignments.GetAll().Select(a => a.Title));
        Assert.Collection(result.Messages,
            m => Assert.StartsWith("Row 3: Expected 8 fields, found 2", m),
            m => Assert.StartsWith("Row 4: Expected 8 fields, found 9", m),
            m => Assert.StartsWith("Row 5: Unexpected quote", m),
            m => Assert.StartsWith("Row 6: Unexpected quote", m),
            m => Assert.StartsWith("Row 8: Missing closing quote", m));
    }

    [Theory]
    [InlineData("Lab", "   ", "title")]
    [InlineData("Math", "", "not found")]
    [InlineData("Math", "Unknown", "not found")]
    [InlineData("2001-01-02 12:30", "invalid", "due date")]
    [InlineData("Medium", "2", "Unknown Priority")]
    [InlineData("Homework", "Essay", "Unknown Category")]
    [InlineData("Open", "Done", "Unknown Status")]
    [InlineData("1.5", "-1", "Estimated hours")]
    [InlineData("1.5", "NaN", "Estimated hours")]
    [InlineData("1.5", "1e999", "Estimated hours")]
    public void InvalidField_SkipsRecordBeforePersistence(string field, string replacement, string reason)
    {
        var result = Import(Header + "\n" + Valid.Replace(field, replacement));

        Assert.Equal((0, 1), (result.ImportedCount, result.SkippedCount));
        string message = Assert.Single(result.Messages);
        Assert.StartsWith("Row 2:", message);
        Assert.Contains(reason, message);
        Assert.Equal(0, assignments.AddAttempts);
    }

    [Theory]
    [InlineData("Math")]
    [InlineData("MATH")]
    [InlineData(" Math ")]
    public void ExportedCourseWithAmbiguousName_CannotBeReimported(string otherName)
    {
        courses.Add(new Course { Name = otherName, Code = "MATH2" });
        int id = assignments.Add(Sample());
        service.ExportAssignmentsToCsv(path);
        assignments.Delete(id);

        var result = service.ImportAssignmentsFromCsv(path);

        Assert.Equal((0, 1), (result.ImportedCount, result.SkippedCount));
        Assert.Contains("More than one course is named 'Math'", Assert.Single(result.Messages));
        Assert.Empty(assignments.GetAll());
    }

    [Theory]
    [InlineData("en-US", "2001-01-02", 1, 2, 23, 59, 0)]
    [InlineData("en-GB", "2001-01-02 00:00", 1, 2, 0, 0, 0)]
    [InlineData("en-US", "2001-01-02 12:30:59", 1, 2, 12, 30, 59)]
    [InlineData("en-US", "09/12/2001", 9, 12, 23, 59, 0)]
    [InlineData("en-GB", "09/12/2001", 12, 9, 23, 59, 0)]
    [InlineData("en-US", "31/12/2001 9:15", 12, 31, 9, 15, 0)]
    [InlineData("en-GB", "12/31/2001 5:15 PM", 12, 31, 17, 15, 0)]
    public void HistoricalDeadlines_UseLocalDateOrderAndPreserveExplicitTimes(
        string culture, string date, int month, int day, int hour, int minute, int second)
    {
        var previous = CultureInfo.CurrentCulture;
        try
        {
            CultureInfo.CurrentCulture = new CultureInfo(culture, false);
            var saved = ImportOne(Header + "\n" + Valid.Replace("2001-01-02 12:30", date));
            Assert.Equal(new DateTime(2001, month, day, hour, minute, second), saved.DueDate);
        }
        finally
        {
            CultureInfo.CurrentCulture = previous;
        }
    }

    [Fact]
    public void Hours_RequireInvariantDecimalPointEvenInGermanCulture()
    {
        var previous = CultureInfo.CurrentCulture;
        try
        {
            CultureInfo.CurrentCulture = new CultureInfo("de-DE", false);
            var result = Import(Header + "\n" + Valid.Replace("1.5", "\"1,5\"") + "\n" + Valid);

            Assert.Equal((1, 1), (result.ImportedCount, result.SkippedCount));
            Assert.StartsWith("Row 2: Estimated hours", Assert.Single(result.Messages));
            Assert.Equal(1.5, Assert.Single(assignments.GetAll()).EstimatedHours);
        }
        finally
        {
            CultureInfo.CurrentCulture = previous;
        }
    }

    [Fact]
    public void ImportingSameFileTwice_SkipsEveryRowAsDuplicate()
    {
        var first = Import(Header + "\n" + Valid);
        var second = service.ImportAssignmentsFromCsv(path);

        Assert.Equal((1, 0, 0), (first.ImportedCount, first.DuplicateCount, first.SkippedCount));
        Assert.Equal((0, 1, 0), (second.ImportedCount, second.DuplicateCount, second.SkippedCount));
        Assert.Empty(second.Messages);
        Assert.Single(assignments.GetAll());
    }

    [Fact]
    public void DuplicateRow_LeavesTheExistingAssignmentUnchanged()
    {
        int id = assignments.Add(new Assignment
        {
            CourseId = mathId, Title = "Lab", DueDate = new DateTime(2001, 1, 2, 12, 30, 0),
            Priority = Priority.Low, Status = Status.Completed, EstimatedHours = 9, Description = "Mine"
        });

        // Same title, course and due date, but every other field differs.
        var result = Import(Header + "\n" + Valid);

        Assert.Equal((0, 1), (result.ImportedCount, result.DuplicateCount));
        var stored = Assert.Single(assignments.GetAll());
        Assert.Equal((id, Priority.Low, Status.Completed, 9.0, "Mine"),
            (stored.Id, stored.Priority, stored.Status, stored.EstimatedHours, stored.Description));
    }

    [Theory]
    [InlineData("Lab")]
    [InlineData("LAB")]
    [InlineData("  lab  ")]
    [InlineData("\"  Lab\t\"")]
    public void TitleDifferingOnlyInCaseOrOuterSpaces_IsSkippedAsDuplicate(string title)
    {
        assignments.Add(new Assignment { CourseId = mathId, Title = " Lab ", DueDate = new DateTime(2001, 1, 2, 12, 30, 0) });

        var result = Import(Header + "\n" + Valid.Replace("Lab,", title + ","));

        Assert.Equal((0, 1, 0), (result.ImportedCount, result.DuplicateCount, result.SkippedCount));
        Assert.Single(assignments.GetAll());
    }

    [Fact]
    public void SameDeadlineStoredAsLocalTime_IsStillADuplicate()
    {
        // Assignments created in the app can carry a Local date kind; the clock time is what matters.
        var local = DateTime.SpecifyKind(new DateTime(2001, 1, 2, 12, 30, 0), DateTimeKind.Local);
        assignments.Add(new Assignment { CourseId = mathId, Title = "Lab", DueDate = local });

        var result = Import(Header + "\n" + Valid);

        Assert.Equal((0, 1), (result.ImportedCount, result.DuplicateCount));
    }

    [Fact]
    public void SimilarButDifferentAssignments_AllImport()
    {
        int physicsId = courses.Add(new Course { Name = "Physics" });
        assignments.Add(new Assignment { CourseId = mathId, Title = "Lab 3", DueDate = new DateTime(2001, 1, 2, 12, 30, 0) });
        string lab3 = Valid.Replace("Lab,", "Lab 3,");

        var result = Import(Header + "\n" +
            Valid.Replace("Lab,", "Lab 4,") + "\n" +                         // different title
            lab3.Replace("2001-01-02 12:30", "2001-01-09 12:30") + "\n" +    // different date
            lab3.Replace("2001-01-02 12:30", "2001-01-02 12:31") + "\n" +    // one minute later
            lab3.Replace(",Math,", ",Physics,"));                            // different course

        Assert.Equal((4, 0, 0), (result.ImportedCount, result.DuplicateCount, result.SkippedCount));
        Assert.Equal(5, assignments.GetAll().Count);
        Assert.Single(assignments.GetAll(), a => a.CourseId == physicsId);
    }

    [Fact]
    public void MixedFile_CountsImportedDuplicateAndErrorRowsSeparately()
    {
        assignments.Add(new Assignment { CourseId = mathId, Title = "Existing", DueDate = new DateTime(2001, 1, 2, 12, 30, 0) });

        var result = Import(Header + "\n" +
            Valid.Replace("Lab,", "New A,") + "\n" +        // imported
            Valid.Replace("Lab,", "existing,") + "\n" +     // duplicate of a saved assignment
            Valid.Replace("Lab,", "New B,") + "\n" +        // imported
            Valid.Replace("Lab,", "NEW A ,") + "\n" +       // duplicate of a row earlier in this file
            Valid.Replace("Math", "Unknown"));              // error

        Assert.Equal((2, 2, 1), (result.ImportedCount, result.DuplicateCount, result.SkippedCount));
        Assert.StartsWith("Row 6:", Assert.Single(result.Messages));
        Assert.Equal(new[] { "Existing", "New A", "New B" }, assignments.GetAll().Select(a => a.Title));
    }

    [Fact]
    public void RowAfterAFailedInsert_IsNotTreatedAsDuplicate()
    {
        // Only saved rows count, so a retry of the same row later in the file can still import.
        assignments.AddFailure = new InvalidOperationException("Temporary failure");
        File.WriteAllText(path, Header + "\n" + Valid + "\n");
        var failed = service.ImportAssignmentsFromCsv(path);
        assignments.AddFailure = null;
        var retried = service.ImportAssignmentsFromCsv(path);

        Assert.Equal((0, 0, 1), (failed.ImportedCount, failed.DuplicateCount, failed.SkippedCount));
        Assert.Equal((1, 0, 0), (retried.ImportedCount, retried.DuplicateCount, retried.SkippedCount));
    }

    [Fact]
    public void InsertFailure_ReportsSkippedRowWithoutLeakingExceptionDetails()
    {
        assignments.AddFailure = new InvalidOperationException("Internal failure");

        var result = Import(Header + "\n" + Valid);

        Assert.Equal((0, 1), (result.ImportedCount, result.SkippedCount));
        Assert.Equal("Row 2: could not save the assignment.", Assert.Single(result.Messages));
        Assert.Empty(assignments.GetAll());
    }

    [Fact]
    public void MissingInputAndInvalidUtf8_ReportReadErrorsWithoutInserting()
    {
        var missing = service.ImportAssignmentsFromCsv(path);
        File.WriteAllBytes(path, new byte[] { 0xFF, 0x41, 0x42 });
        var invalid = service.ImportAssignmentsFromCsv(path);

        foreach (var result in new[] { missing, invalid })
        {
            Assert.Equal((0, 0), (result.ImportedCount, result.SkippedCount));
            Assert.StartsWith("Could not read the CSV", Assert.Single(result.Messages));
        }
        Assert.Empty(assignments.GetAll());
    }

    [Fact]
    public void Export_MissingParentDirectoryPropagatesFileError()
    {
        string missing = Path.Combine(folder.FullName, "missing", "out.csv");

        Assert.Throws<DirectoryNotFoundException>(() => service.ExportAssignmentsToCsv(missing));
        Assert.False(File.Exists(missing));
    }
}
