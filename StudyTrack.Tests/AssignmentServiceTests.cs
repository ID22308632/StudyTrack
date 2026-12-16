using StudyTrack.Helpers;
using StudyTrack.Models;
using StudyTrack.Services;
using StudyTrack.Tests.Fakes;

namespace StudyTrack.Tests;

public class AssignmentServiceTests
{
    private readonly FakeCourseRepository courses = new();
    private readonly FakeSubTaskRepository subTasks = new();
    private readonly FakeAssignmentRepository assignments;
    private readonly AssignmentService service;
    private readonly int courseId;

    public AssignmentServiceTests()
    {
        assignments = new FakeAssignmentRepository(subTasks);
        service = new AssignmentService(assignments, courses, subTasks);
        courseId = courses.Add(new Course { Name = "Databases" });
    }

    private Assignment NewAssignment(string title = "Lab report")
    {
        return new Assignment
        {
            CourseId = courseId,
            Title = title,
            DueDate = DateTime.Today.AddDays(7),
            Priority = Priority.Medium,
            Category = Category.Homework,
            Status = Status.Open
        };
    }

    // The service reads the local date internally. Repeat a read only if it crossed midnight.
    private static T ReadForToday<T>(Func<DateTime, T> read)
    {
        DateTime today = DateTime.Today;
        T result = read(today);
        DateTime after = DateTime.Today;
        return today == after ? result : read(after);
    }

    [Fact]
    public void CreateNewAssignment_StartsOpenAndUnassignedWithTomorrowEveningAsTheDeadline()
    {
        DateTime before = DateTime.Today;

        var item = service.CreateNewAssignment();

        DateTime after = DateTime.Today;
        Assert.Equal(0, item.Id);
        Assert.Equal(0, item.CourseId);
        Assert.Empty(item.Title);
        Assert.Empty(item.Description);
        Assert.InRange(item.DueDate.Date, before.AddDays(1), after.AddDays(1));
        Assert.Equal(new TimeSpan(23, 59, 0), item.DueDate.TimeOfDay);
        Assert.Equal(Priority.Medium, item.Priority);
        Assert.Equal(Category.Homework, item.Category);
        Assert.Equal(Status.Open, item.Status);
        Assert.Equal(0, item.EstimatedHours);
        Assert.Null(item.CompletedDate);
    }

    // Field validation

    [Theory]
    [InlineData(0, "")]
    [InlineData(1.75, "Include the diagram")]
    [InlineData(999_999.5, "")]
    [InlineData(1_000_000, "")]
    public void Validation_AcceptsSupportedHoursAndOptionalDescriptions(double hours, string description)
    {
        var item = NewAssignment();
        item.EstimatedHours = hours;
        item.Description = description;

        var errors = service.GetValidationErrors(item, isNew: true);
        int id = service.Add(item);

        Assert.Empty(errors);
        var stored = Assert.Single(assignments.GetAll());
        Assert.Equal(id, stored.Id);
        Assert.Equal(hours, stored.EstimatedHours);
        Assert.Equal(description, stored.Description);
    }

    [Theory]
    [InlineData("")]
    [InlineData("  \t ")]
    public void Validation_RejectsBlankTitles(string title)
    {
        AssertRejected(NewAssignment(title), nameof(Assignment.Title));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(999)]
    public void Validation_RejectsMissingOrUnknownCourses(int invalidId)
    {
        var item = NewAssignment();
        item.CourseId = invalidId;

        AssertRejected(item, nameof(Assignment.CourseId));
    }

    [Theory]
    [InlineData(-0.25)]
    [InlineData(1_000_000.01)]
    [InlineData(1_000_001)]
    [InlineData(double.MaxValue)]
    [InlineData(double.NaN)]
    [InlineData(double.PositiveInfinity)]
    [InlineData(double.NegativeInfinity)]
    public void Validation_RejectsOutOfRangeOrNonfiniteHours(double hours)
    {
        var item = NewAssignment();
        item.EstimatedHours = hours;

        AssertRejected(item, nameof(Assignment.EstimatedHours));
    }

    private void AssertRejected(Assignment invalid, string field)
    {
        int id = assignments.Add(NewAssignment("Original"));

        var errors = service.GetValidationErrors(invalid, isNew: true);

        Assert.Equal(field, Assert.Single(errors).Key);
        Assert.False(string.IsNullOrWhiteSpace(errors[field]));
        Assert.Throws<ValidationException>(() => service.Add(invalid));

        // Importing an old row must still enforce each unrelated field rule.
        invalid.DueDate = DateTime.Today.AddDays(-90);
        Assert.Throws<ValidationException>(() => service.Add(invalid, isImport: true));
        invalid.Id = id;
        Assert.Throws<ValidationException>(() => service.Update(invalid));
        Assert.Equal(1, assignments.AddAttempts); // Only the original record.
        Assert.Equal(0, assignments.UpdateAttempts);
        Assert.Equal("Original", Assert.Single(assignments.GetAll()).Title);
    }

    [Fact]
    public void Validation_ReturnsAllInvalidFieldsTogether()
    {
        var item = NewAssignment("");
        item.CourseId = 0;
        item.EstimatedHours = -1;
        item.DueDate = DateTime.Today.AddDays(-60);

        var errors = service.GetValidationErrors(item, isNew: true);

        Assert.Contains(nameof(Assignment.Title), errors.Keys);
        Assert.Contains(nameof(Assignment.CourseId), errors.Keys);
        Assert.Contains(nameof(Assignment.EstimatedHours), errors.Keys);
        Assert.Contains(nameof(Assignment.DueDate), errors.Keys);
    }

    [Fact]
    public void Validation_NullAssignmentCannotBeSaved()
    {
        var errors = service.GetValidationErrors(null!, isNew: true);

        Assert.Contains(nameof(Assignment), errors.Keys);
        Assert.Throws<ValidationException>(() => service.Add(null!));
        Assert.Throws<ValidationException>(() => service.Update(null!));
        Assert.Equal(0, assignments.AddAttempts);
        Assert.Equal(0, assignments.UpdateAttempts);
    }

    [Fact]
    public void AddWithSubTasks_ExcessiveHoursPreventParentAndChildWrites()
    {
        var item = NewAssignment();
        item.EstimatedHours = 1_000_001;

        Assert.Throws<ValidationException>(() => service.AddWithSubTasks(item, PendingSteps()));

        Assert.Equal(0, assignments.AddAttempts);
        Assert.Equal(0, subTasks.AddAttempts);
    }

    [Fact]
    public void Update_LegacyHoursRemainUnchangedUntilAValidReplacementIsSaved()
    {
        // Seed an old record directly, bypassing the validation used for new records.
        var legacy = NewAssignment();
        legacy.EstimatedHours = double.MaxValue;
        int id = assignments.Add(legacy);
        var edited = service.GetById(id)!;
        edited.Title = "Revised report";

        Assert.Throws<ValidationException>(() => service.Update(edited));
        Assert.Equal(0, assignments.UpdateAttempts);
        Assert.Equal(double.MaxValue, assignments.GetById(id)!.EstimatedHours);

        edited.EstimatedHours = 0;
        service.Update(edited);

        Assert.Equal(0, assignments.GetById(id)!.EstimatedHours);
        Assert.Equal(1, assignments.UpdateAttempts);
    }

    [Fact]
    public void CsvImport_SkipsExcessiveHoursAndContinuesWithAValidHistoricalRow()
    {
        var transfer = new DataTransferService(service, new CourseService(courses));
        string path = Path.GetTempFileName();
        try
        {
            File.WriteAllText(path, """
                Title,Course,DueDate,Priority,Category,Status,EstimatedHours,Description
                Too large,Databases,2001-01-02 12:00,Medium,Homework,Open,1000001,
                Valid,Databases,2001-01-03 12:00,Medium,Homework,Open,1000000,
                """);

            var result = transfer.ImportAssignmentsFromCsv(path);

            Assert.Equal(1, result.ImportedCount);
            Assert.Equal(1, result.SkippedCount);
            string message = Assert.Single(result.Messages);
            Assert.StartsWith("Row 2: Estimated hours", message);
            Assert.Contains(1_000_000.ToString("N0"), message);
            var stored = Assert.Single(assignments.GetAll());
            Assert.Equal("Valid", stored.Title);
            Assert.Equal(1_000_000, stored.EstimatedHours);
            Assert.Equal(new DateTime(2001, 1, 3, 12, 0, 0), stored.DueDate);
        }
        finally
        {
            File.Delete(path);
        }
    }

    // Calendar dates

    [Theory]
    [InlineData(-30)]
    [InlineData(-1)]
    [InlineData(0)]
    [InlineData(1)]
    [InlineData(120)]
    public void DueDate_NewAssignmentsAllowDatesFromThirtyDaysAgoOnward(int days)
    {
        var item = NewAssignment();

        var errors = ReadForToday(today =>
        {
            item.DueDate = today.AddDays(days);
            return service.GetValidationErrors(item, isNew: true);
        });

        Assert.Empty(errors);
    }

    [Fact]
    public void DueDate_EvenTheLastMinuteOfDayThirtyOneIsTooOldForNormalCreation()
    {
        var item = NewAssignment();
        item.DueDate = DateTime.Today.AddDays(-31).AddHours(23).AddMinutes(59);

        var errors = service.GetValidationErrors(item, isNew: true);

        Assert.Equal(nameof(Assignment.DueDate), Assert.Single(errors).Key);
        Assert.Throws<ValidationException>(() => service.Add(item));
        Assert.Throws<ValidationException>(() => service.AddWithSubTasks(item, new List<SubTask>()));
        Assert.Equal(0, assignments.AddAttempts);
    }

    [Fact]
    public void DueDate_AnImportedHistoricalDeadlineCanBeKeptWhenEditing()
    {
        var item = NewAssignment();
        item.DueDate = DateTime.Today.AddYears(-2);
        Assert.Empty(service.GetValidationErrors(item, isNew: false));

        int id = service.Add(item, isImport: true);
        var edited = assignments.GetById(id)!;
        Assert.Equal(item.DueDate, edited.DueDate);
        edited.Title = "Updated report";
        service.Update(edited);

        var stored = Assert.Single(assignments.GetAll());
        Assert.Equal(item.DueDate, stored.DueDate);
        Assert.Equal("Updated report", stored.Title);
    }

    [Theory]
    [InlineData(Status.Completed, -10, 0, "Completed")]
    [InlineData(Status.Completed, 0, 12, "Completed")]
    [InlineData(Status.Completed, 5, 12, "Completed")]
    [InlineData(Status.Open, -1, 23, "Overdue")]
    [InlineData(Status.InProgress, -1, 23, "Overdue")]
    [InlineData(Status.Open, 0, 0, "Due Today")]
    [InlineData(Status.InProgress, 0, 23, "Due Today")]
    [InlineData(Status.Open, 1, 12, "Due Soon")]
    [InlineData(Status.Open, 2, 12, "Due Soon")]
    [InlineData(Status.InProgress, 3, 23, "Due Soon")]
    [InlineData(Status.Open, 4, 0, "Upcoming")]
    [InlineData(Status.Open, 30, 12, "Upcoming")]
    public void Urgency_UsesCompletionFirstThenCalendarDays(Status status, int days, int hour, string expected)
    {
        var item = NewAssignment();
        item.Status = status;

        string label = ReadForToday(today =>
        {
            item.DueDate = today.AddDays(days).AddHours(hour);
            return service.GetUrgencyLabel(item);
        });

        Assert.Equal(expected, label);
    }

    [Theory]
    [InlineData(Priority.High, 2, 28)]
    [InlineData(Priority.Medium, 2, 18)]
    [InlineData(Priority.Low, 2, 8)]
    [InlineData(Priority.Medium, 0, 20)]
    [InlineData(Priority.Low, -3, 13)]
    [InlineData(Priority.High, 31, -1)]
    public void PriorityScore_UsesPriorityPointsAndCalendarDays(Priority priority, int days, int expected)
    {
        var item = NewAssignment();
        item.Priority = priority;

        int score = ReadForToday(today =>
        {
            item.DueDate = today.AddDays(days).AddHours(23);
            return service.GetPriorityScore(item);
        });

        Assert.Equal(expected, score);
    }

    [Fact]
    public void Sorting_EmptyRepositoryHasNoUrgentAssignments()
    {
        Assert.Empty(service.GetSortedByUrgency());
    }

    [Fact]
    public void Sorting_RanksActiveAssignmentsAcrossCoursesByScoreThenDeadlineThenId()
    {
        int otherCourse = courses.Add(new Course { Name = "Networks" });
        var today = DateTime.Today;
        var later = NewAssignment();
        later.Priority = Priority.High;
        later.DueDate = today.AddDays(10);
        int laterId = assignments.Add(later); // 20

        var afternoon = NewAssignment();
        afternoon.DueDate = today.AddHours(15);
        int afternoonId = assignments.Add(afternoon); // 20

        var morning = NewAssignment();
        morning.DueDate = today.AddHours(9);
        morning.Status = Status.InProgress;
        morning.CourseId = otherCourse;
        int firstId = assignments.Add(morning); // 20
        int secondId = assignments.Add(morning); // 20

        var overdue = NewAssignment();
        overdue.Priority = Priority.Low;
        overdue.DueDate = today.AddDays(-12);
        int overdueId = assignments.Add(overdue); // 22

        var high = NewAssignment();
        high.Priority = Priority.High;
        high.DueDate = today.AddDays(2);
        int highId = assignments.Add(high); // 28, ahead of the overdue low-priority item

        var completed = NewAssignment();
        completed.Status = Status.Completed;
        completed.Priority = Priority.High;
        completed.DueDate = today.AddDays(-15);
        assignments.Add(completed);

        // A stable sort alone must not accidentally pass the ID tie-break check.
        assignments.ReverseReadOrder = true;
        var sorted = ReadForToday(_ => service.GetSortedByUrgency());

        Assert.Equal(new[] { highId, overdueId, firstId, secondId, afternoonId, laterId }, sorted.Select(a => a.Id));
    }

    // Completion and reopening

    [Theory]
    [InlineData(Status.Open)]
    [InlineData(Status.InProgress)]
    [InlineData(Status.Completed)]
    public void Completion_MarkCompletedSetsAFreshTimestampEvenForAnAlreadyCompletedItem(Status status)
    {
        var item = NewAssignment();
        item.Status = status;
        if (status == Status.Completed) item.CompletedDate = new DateTime(2020, 1, 1);
        int id = assignments.Add(item);
        DateTime before = DateTime.Now;

        service.MarkCompleted(id);

        DateTime after = DateTime.Now;
        var stored = assignments.GetById(id)!;
        Assert.Equal(Status.Completed, stored.Status);
        Assert.NotNull(stored.CompletedDate);
        Assert.InRange(stored.CompletedDate.Value, before, after);
    }

    [Fact]
    public void Completion_MissingAssignmentThrowsBeforeUpdating()
    {
        Assert.Throws<ValidationException>(() => service.MarkCompleted(999));

        Assert.Equal(0, assignments.UpdateAttempts);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void Completion_SavingAsCompletedFillsAMissingTimestamp(bool editing)
    {
        var item = NewAssignment();
        if (editing) item.Id = assignments.Add(item);
        item.Status = Status.Completed;
        DateTime before = DateTime.Now;

        if (editing) service.Update(item);
        else service.Add(item);

        DateTime after = DateTime.Now;
        var stored = Assert.Single(assignments.GetAll());
        Assert.Equal(Status.Completed, stored.Status);
        Assert.NotNull(stored.CompletedDate);
        Assert.InRange(stored.CompletedDate.Value, before, after);
    }

    [Fact]
    public void Completion_EditingACompletedAssignmentPreservesTheOriginalTimestamp()
    {
        var item = NewAssignment();
        item.Status = Status.Completed;
        var original = new DateTime(2022, 5, 6, 12, 30, 0);
        item.CompletedDate = original;
        int id = service.Add(item, isImport: true);
        var edited = assignments.GetById(id)!;
        edited.Title = "Revised report";

        service.Update(edited);

        var stored = assignments.GetById(id)!;
        Assert.Equal(original, stored.CompletedDate);
        Assert.Equal("Revised report", stored.Title);
    }

    [Theory]
    [InlineData(Status.Open)]
    [InlineData(Status.InProgress)]
    public void Completion_UpdatingToAnActiveStatusClearsTheOldTimestamp(Status status)
    {
        var item = NewAssignment();
        item.Status = Status.Completed;
        item.CompletedDate = new DateTime(2023, 5, 6);
        item.Id = assignments.Add(item);

        // Leave the timestamp in place so the service must clear it itself.
        item.Status = status;
        service.Update(item);

        var stored = assignments.GetById(item.Id)!;
        Assert.Equal(status, stored.Status);
        Assert.Null(stored.CompletedDate);
    }

    // Subtask progress

    [Theory]
    [InlineData(0, 0, 0)]
    [InlineData(1, 0, 0)]
    [InlineData(1, 1, 100)]
    [InlineData(3, 0, 0)]
    [InlineData(3, 3, 100)]
    [InlineData(4, 3, 75)]
    [InlineData(3, 1, 33.33333333333333)]
    public void Progress_UsesOnlyTheRequestedAssignmentsSubTasks(int total, int done, double expected)
    {
        int id = assignments.Add(NewAssignment());
        int other = assignments.Add(NewAssignment("Other"));
        subTasks.Add(new SubTask { AssignmentId = other, Title = "Read", IsDone = true });
        subTasks.Add(new SubTask { AssignmentId = other, Title = "Write" });
        for (int i = 0; i < total; i++)
        {
            subTasks.Add(new SubTask { AssignmentId = id, Title = $"Step {i + 1}", IsDone = i < done });
        }

        double progress = service.GetSubTaskProgress(id);

        Assert.Equal(expected, progress, 10);
    }

    [Fact]
    public void Progress_CompletingTheLastSubTaskDoesNotCompleteItsParent()
    {
        int id = assignments.Add(NewAssignment());
        int childId = service.AddSubTask(new SubTask { AssignmentId = id, Title = "Review" });

        service.ToggleSubTask(childId);

        Assert.Equal(100, service.GetSubTaskProgress(id));
        var parent = assignments.GetById(id)!;
        Assert.Equal(Status.Open, parent.Status);
        Assert.Null(parent.CompletedDate);
    }

    [Fact]
    public void Progress_CompletingTheParentDoesNotFinishItsSubTasks()
    {
        int id = assignments.Add(NewAssignment());
        subTasks.Add(new SubTask { AssignmentId = id, Title = "Review" });

        service.MarkCompleted(id);

        Assert.Equal(Status.Completed, assignments.GetById(id)!.Status);
        Assert.False(Assert.Single(service.GetSubTasks(id)).IsDone);
        Assert.Equal(0, service.GetSubTaskProgress(id));
    }

    [Fact]
    public void Progress_MissingParentOrSubTaskCannotBeChanged()
    {
        var child = new SubTask { AssignmentId = 999, Title = "Review" };

        Assert.Throws<ValidationException>(() => service.AddSubTask(child));
        Assert.Throws<ValidationException>(() => service.ToggleSubTask(999));
        Assert.Equal(0, subTasks.AddAttempts);
    }

    // Creating an assignment and its pending subtasks

    private static List<SubTask> PendingSteps() => new List<SubTask>
    {
        new SubTask { Title = "Read", IsDone = true },
        new SubTask { Title = "Write" }
    };

    [Fact]
    public void AddWithSubTasks_EmptyListSavesJustTheParent()
    {
        int id = service.AddWithSubTasks(NewAssignment(), new List<SubTask>());

        Assert.Equal(id, Assert.Single(assignments.GetAll()).Id);
        Assert.Equal(0, subTasks.AddAttempts);
    }

    [Fact]
    public void AddWithSubTasks_UsesGeneratedIdAndKeepsPendingObjectsUnchanged()
    {
        int otherId = assignments.Add(NewAssignment("Other"));
        var pending = PendingSteps();
        pending[0].AssignmentId = otherId;

        int id = service.AddWithSubTasks(NewAssignment(), pending);

        Assert.NotEqual(otherId, id);
        Assert.Equal("Lab report", assignments.GetById(id)!.Title);
        var saved = subTasks.GetAll();
        Assert.All(saved, step => Assert.Equal(id, step.AssignmentId));
        Assert.Equal(new[] { "Read", "Write" }, saved.Select(step => step.Title));
        Assert.True(saved[0].IsDone);
        Assert.False(saved[1].IsDone);
        Assert.Equal(otherId, pending[0].AssignmentId);
        Assert.Equal(0, pending[1].AssignmentId);
        Assert.All(pending, step => Assert.Equal(0, step.Id));
    }

    [Fact]
    public void AddWithSubTasks_InvalidParentPreventsAllWrites()
    {
        Assert.Throws<ValidationException>(() => service.AddWithSubTasks(NewAssignment(""), PendingSteps()));

        Assert.Equal(0, assignments.AddAttempts);
        Assert.Equal(0, subTasks.AddAttempts);
    }

    [Theory]
    [InlineData("")]
    [InlineData("  ")]
    public void AddWithSubTasks_ChecksEvenTheLastTitleBeforeSavingTheParent(string invalidTitle)
    {
        var pending = PendingSteps();
        pending[1].Title = invalidTitle;

        Assert.Throws<ValidationException>(() => service.AddWithSubTasks(NewAssignment(), pending));

        Assert.Equal(0, assignments.AddAttempts);
        Assert.Equal(0, subTasks.AddAttempts);
    }

    [Fact]
    public void AddWithSubTasks_RejectsMissingListOrMissingChildBeforeSaving()
    {
        var pending = PendingSteps();
        pending.Add(null!);

        Assert.Throws<ValidationException>(() => service.AddWithSubTasks(NewAssignment(), null!));
        Assert.Throws<ValidationException>(() => service.AddWithSubTasks(NewAssignment(), pending));
        Assert.Equal(0, assignments.AddAttempts);
        Assert.Equal(0, subTasks.AddAttempts);
    }

    [Fact]
    public void AddWithSubTasks_ParentFailureStopsBeforeChildrenOrCleanup()
    {
        assignments.AddFailure = new InvalidOperationException("Parent insert failed.");

        var error = Assert.Throws<InvalidOperationException>(
            () => service.AddWithSubTasks(NewAssignment(), PendingSteps()));

        Assert.Same(assignments.AddFailure, error);
        Assert.Empty(assignments.GetAll());
        Assert.Equal(0, subTasks.AddAttempts);
        Assert.Null(assignments.LastDeleteId);
    }

    [Theory]
    [InlineData(1)]
    [InlineData(2)]
    public void AddWithSubTasks_ChildFailureDeletesOnlyTheNewParentAndItsChildren(int failingInsert)
    {
        int otherId = assignments.Add(NewAssignment("Other"));
        int otherChild = subTasks.Add(new SubTask { AssignmentId = otherId, Title = "Keep" });
        subTasks.FailOnAddAttempt = subTasks.AddAttempts + failingInsert;

        var error = Assert.Throws<InvalidOperationException>(
            () => service.AddWithSubTasks(NewAssignment(), PendingSteps()));

        Assert.Same(subTasks.AddFailure, error.InnerException);
        Assert.Equal(otherId + 1, assignments.LastDeleteId);
        Assert.Equal(otherId, Assert.Single(assignments.GetAll()).Id);
        Assert.Equal(otherChild, Assert.Single(subTasks.GetAll()).Id);
    }

    [Fact]
    public void AddWithSubTasks_FailedCleanupReportsBothErrorsAndLeavesAPartialSave()
    {
        subTasks.FailOnAddAttempt = 2;
        assignments.DeleteFailure = new InvalidOperationException("Cleanup failed.");

        var error = Assert.Throws<InvalidOperationException>(
            () => service.AddWithSubTasks(NewAssignment(), PendingSteps()));

        var causes = Assert.IsType<AggregateException>(error.InnerException);
        Assert.Collection(causes.InnerExceptions,
            cause => Assert.Same(subTasks.AddFailure, cause),
            cause => Assert.Same(assignments.DeleteFailure, cause));
        var parent = Assert.Single(assignments.GetAll());
        Assert.Equal(parent.Id, assignments.LastDeleteId);
        var saved = Assert.Single(subTasks.GetAll());
        Assert.Equal(parent.Id, saved.AssignmentId);
        Assert.Equal("Read", saved.Title);
    }

    // Repository interactions

    [Fact]
    public void Repository_AddReturnsGeneratedIdAndUpdateChangesOnlyThatRecord()
    {
        int keepId = assignments.Add(NewAssignment("Keep"));
        int id = service.Add(NewAssignment());
        Assert.NotEqual(keepId, id);
        var edited = assignments.GetById(id)!;
        edited.Title = "Changed";
        edited.Priority = Priority.High;
        edited.Category = Category.Project;
        edited.EstimatedHours = 2.5;

        service.Update(edited);

        Assert.Equal(1, assignments.UpdateAttempts);
        var stored = assignments.GetById(id)!;
        Assert.Equal("Changed", stored.Title);
        Assert.Equal(Priority.High, stored.Priority);
        Assert.Equal(Category.Project, stored.Category);
        Assert.Equal(2.5, stored.EstimatedHours);
        Assert.Equal("Keep", assignments.GetById(keepId)!.Title);
    }

    [Fact]
    public void Repository_DeleteTargetsOnlyTheRequestedId()
    {
        int keep = assignments.Add(NewAssignment("Keep"));
        int remove = assignments.Add(NewAssignment("Remove"));

        service.Delete(remove);

        Assert.Equal(remove, assignments.LastDeleteId);
        Assert.Null(assignments.GetById(remove));
        Assert.Equal(keep, Assert.Single(assignments.GetAll()).Id);
    }

    [Fact]
    public void Repository_CourseAndStatusFiltersSelectDifferentSubsets()
    {
        int open = assignments.Add(NewAssignment());
        var active = NewAssignment();
        active.Status = Status.InProgress;
        int first = assignments.Add(active);
        active.CourseId = courses.Add(new Course { Name = "Networks" });
        int second = assignments.Add(active);

        var byCourse = service.GetByCourse(courseId);
        var byStatus = service.GetByStatus(Status.InProgress);

        Assert.Equal(new[] { open, first }, byCourse.Select(item => item.Id).OrderBy(id => id));
        Assert.Equal(new[] { first, second }, byStatus.Select(item => item.Id).OrderBy(id => id));
    }

    [Fact]
    public void Repository_SearchForwardsLiteralTextAndReturnsTheMatches()
    {
        assignments.Add(NewAssignment("Unrelated"));
        var item = NewAssignment();
        item.Description = "Finish 50% of the report";
        int id = assignments.Add(item);

        var matches = service.Search("50%");

        Assert.Equal("50%", assignments.LastSearchText);
        Assert.Equal(id, Assert.Single(matches).Id);
    }

    [Fact]
    public void Repository_DateRangePreservesBothExactTimeEndpoints()
    {
        var start = new DateTime(2026, 12, 9, 9, 15, 0);
        var end = start.AddHours(2);
        var item = NewAssignment();
        item.DueDate = start.AddTicks(-1);
        assignments.Add(item);
        item.DueDate = start;
        int first = assignments.Add(item);
        item.DueDate = end;
        int last = assignments.Add(item);
        item.DueDate = end.AddTicks(1);
        assignments.Add(item);

        var matches = service.GetDueBetween(start, end);

        Assert.Equal(new[] { first, last }, matches.Select(match => match.Id).OrderBy(id => id));
    }
}
