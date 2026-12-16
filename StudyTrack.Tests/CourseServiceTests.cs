using StudyTrack.Helpers;
using StudyTrack.Models;
using StudyTrack.Services;
using StudyTrack.Tests.Fakes;

namespace StudyTrack.Tests;

public class CourseServiceTests
{
    private readonly FakeCourseRepository courses = new();
    private readonly CourseService service;

    public CourseServiceTests()
    {
        service = new CourseService(courses);
    }

    private static Course NewCourse() => new Course
    {
        Name = "Databases",
        Code = "DB101",
        Instructor = "Dr Lee",
        Credits = 3,
        ColorHex = "#8B1E3F"
    };

    private static void AssertDetails(Course expected, Course actual)
    {
        Assert.Equal(expected.Name, actual.Name);
        Assert.Equal(expected.Code, actual.Code);
        Assert.Equal(expected.Instructor, actual.Instructor);
        Assert.Equal(expected.Credits, actual.Credits);
        Assert.Equal(expected.ColorHex, actual.ColorHex);
    }

    // Validation and creation

    [Fact]
    public void Add_ValidCourseReturnsGeneratedIdAndStoresAllFields()
    {
        courses.Add(NewCourse());
        var course = NewCourse();
        course.Code = "DB202";

        int id = service.Add(course);

        var stored = Assert.Single(courses.GetAll(), item => item.Code == "DB202");
        Assert.Equal(stored.Id, id);
        AssertDetails(course, stored);
        Assert.Equal(2, courses.GetAll().Count);
    }

    [Theory]
    [InlineData("")]
    [InlineData("  \t ")]
    [InlineData(null)]
    public void Add_MissingNameReportsNameErrorAndStoresNothing(string? name)
    {
        var course = NewCourse();
        course.Name = name!;

        var errors = service.GetValidationErrors(course);

        Assert.Equal(nameof(Course.Name), Assert.Single(errors).Key);
        Assert.Throws<ValidationException>(() => service.Add(course));
        Assert.Empty(courses.GetAll());
    }

    [Theory]
    [InlineData("  Databases  ", " DB ", " Lee ")]
    [InlineData("Networks", "", "")]
    public void Add_PreservesWhitespaceAndAllowsEmptyOptionalFields(string name, string code, string instructor)
    {
        var course = NewCourse();
        course.Name = name;
        course.Code = code;
        course.Instructor = instructor;

        int id = service.Add(course);

        var stored = Assert.Single(courses.GetAll());
        Assert.Equal(id, stored.Id);
        Assert.Equal(name, stored.Name);
        Assert.Equal(code, stored.Code);
        Assert.Equal(instructor, stored.Instructor);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(4)]
    [InlineData(int.MaxValue)]
    public void Add_AcceptsNonnegativeCredits(int credits)
    {
        var course = NewCourse();
        course.Credits = credits;

        service.Add(course);

        Assert.Equal(credits, Assert.Single(courses.GetAll()).Credits);
    }

    [Fact]
    public void Add_NegativeCreditsRejectedBeforeSaving()
    {
        var course = NewCourse();
        course.Credits = -1;

        var errors = service.GetValidationErrors(course);

        Assert.Equal(nameof(Course.Credits), Assert.Single(errors).Key);
        Assert.Throws<ValidationException>(() => service.Add(course));
        Assert.Empty(courses.GetAll());
    }

    [Fact]
    public void Add_MultipleInvalidFieldsReportsEveryErrorTogether()
    {
        var course = new Course { Credits = -1 };
        var errors = service.GetValidationErrors(course);

        var exception = Assert.Throws<ValidationException>(() => service.Add(course));

        Assert.Equal(3, errors.Count);
        foreach (string key in new[] { nameof(Course.Name), nameof(Course.Credits), nameof(Course.ColorHex) })
        {
            Assert.False(string.IsNullOrWhiteSpace(errors[key]));
            Assert.Contains(errors[key], exception.Message);
        }
        Assert.Empty(courses.GetAll());
    }

    [Fact]
    public void NullCourse_ReportsCourseErrorAndRejectsBothSavePaths()
    {
        var errors = service.GetValidationErrors(null!);

        Assert.Equal(nameof(Course), Assert.Single(errors).Key);
        Assert.Throws<ValidationException>(() => service.Add(null!));
        Assert.Throws<ValidationException>(() => service.Update(null!));
        Assert.Empty(courses.GetAll());
    }

    // The service validates the exact string, including the leading #.

    [Theory]
    [InlineData("#ABCDEF")]
    [InlineData("#abcdef")]
    [InlineData("#aB12Cd")]
    [InlineData("#000000")]
    [InlineData("#FFFFFF")]
    public void Add_ValidRgbColourPreservesCase(string colour)
    {
        var course = NewCourse();
        course.ColorHex = colour;

        service.Add(course);

        Assert.Equal(colour, Assert.Single(courses.GetAll()).ColorHex);
    }

    [Theory]
    [InlineData("123456")]
    [InlineData("#abc")]
    [InlineData("#FF123456")]
    [InlineData("#12345G")]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData(" #123456")]
    [InlineData("#123456 ")]
    [InlineData("#123456\n")]
    [InlineData("Red")]
    [InlineData(null)]
    public void Add_InvalidColourReportsColourErrorAndStoresNothing(string? colour)
    {
        var course = NewCourse();
        course.ColorHex = colour!;

        var errors = service.GetValidationErrors(course);

        Assert.Equal(nameof(Course.ColorHex), Assert.Single(errors).Key);
        Assert.Throws<ValidationException>(() => service.Add(course));
        Assert.Empty(courses.GetAll());
    }

    // Updates and retrieval

    [Fact]
    public void Update_ReplacesAllEditableFieldsWithoutCreatingAnotherCourse()
    {
        int id = courses.Add(NewCourse());
        var edited = new Course
        {
            Id = id, Name = "Networks", Code = "NET", Instructor = "Dr Chen",
            Credits = 5, ColorHex = "#00ff88"
        };

        service.Update(edited);

        var stored = Assert.Single(courses.GetAll());
        Assert.Equal(id, stored.Id);
        AssertDetails(edited, stored);
    }

    [Fact]
    public void Update_InvalidEditLeavesPreviouslyStoredDetailsIntact()
    {
        var original = NewCourse();
        int id = courses.Add(original);
        var edited = service.GetById(id)!;
        edited.Name = "New name";
        edited.Credits = -1;

        Assert.Throws<ValidationException>(() => service.Update(edited));

        AssertDetails(original, Assert.Single(courses.GetAll()));
    }

    [Fact]
    public void Update_UnknownIdDoesNotInsertOrChangeOtherCourses()
    {
        int id = courses.Add(NewCourse());
        var missing = NewCourse();
        missing.Id = id + 1;
        missing.Name = "Missing";

        service.Update(missing);

        var stored = Assert.Single(courses.GetAll());
        Assert.Equal(id, stored.Id);
        AssertDetails(NewCourse(), stored);
    }

    [Fact]
    public void EmptyRepository_ReturnsEmptyListAndNullForUnknownId()
    {
        Assert.Empty(service.GetAll());
        Assert.Null(service.GetById(99));
    }

    // Duplicate names and codes are currently allowed. IDs distinguish records.
    [Theory]
    [InlineData("Databases", "DB202")]
    [InlineData("Networks", "DB101")]
    [InlineData("Databases", "DB101")]
    public void DuplicateFields_RetrievalAndUpdateUseIndependentIds(string name, string code)
    {
        int firstId = service.Add(NewCourse());
        var second = NewCourse();
        second.Name = name;
        second.Code = code;
        second.Instructor = "Dr Chen";
        int secondId = service.Add(second);

        var edited = service.GetById(secondId)!;
        AssertDetails(second, edited);
        edited.Credits = 6;
        service.Update(edited);

        Assert.NotEqual(firstId, secondId);
        var all = service.GetAll();
        Assert.Equal(2, all.Count);
        AssertDetails(NewCourse(), Assert.Single(all, item => item.Id == firstId));
        AssertDetails(edited, Assert.Single(all, item => item.Id == secondId));
    }

    // These tests cover course deletion only. SQLite cascades require integration tests.

    [Fact]
    public void Delete_RemovesOnlyTheRequestedId()
    {
        int keep = courses.Add(NewCourse());
        int remove = courses.Add(NewCourse());

        service.Delete(remove);

        Assert.Null(service.GetById(remove));
        Assert.Equal(keep, Assert.Single(courses.GetAll()).Id);
    }

    [Fact]
    public void Delete_UnknownIdLeavesOtherCoursesIntact()
    {
        int id = courses.Add(NewCourse());

        service.Delete(id + 1);

        Assert.Equal(id, Assert.Single(courses.GetAll()).Id);
    }

    [Fact]
    public void Delete_PropagatesRepositoryFailure()
    {
        int id = courses.Add(NewCourse());
        var failure = new InvalidOperationException("Could not delete course.");
        courses.DeleteFailure = failure;

        var exception = Assert.Throws<InvalidOperationException>(() => service.Delete(id));

        Assert.Same(failure, exception);
        Assert.NotNull(courses.GetById(id));
    }
}
