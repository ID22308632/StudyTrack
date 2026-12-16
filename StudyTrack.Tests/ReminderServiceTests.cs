using StudyTrack.Models;
using StudyTrack.Services;
using StudyTrack.Tests.Fakes;

namespace StudyTrack.Tests;

public class ReminderServiceTests
{
    private static readonly DateTime Now = new DateTime(2026, 12, 31, 15, 30, 0);
    private readonly FakeSettingsService settings = new();
    private readonly FakeAssignmentRepository assignments;
    private readonly AssignmentService assignmentService;
    private readonly ReminderService service;
    private readonly int courseId;
    private readonly int otherCourseId;

    public ReminderServiceTests()
    {
        var courses = new FakeCourseRepository();
        courseId = courses.Add(new Course { Name = "Databases" });
        otherCourseId = courses.Add(new Course { Name = "Networks" });
        var subTasks = new FakeSubTaskRepository();
        assignments = new FakeAssignmentRepository(subTasks);
        assignmentService = new AssignmentService(assignments, courses, subTasks);
        service = new ReminderService(assignmentService, settings);
    }

    // Seed records directly so the current system date cannot affect the test data.
    private int Add(DateTime due, Status status = Status.Open, Priority priority = Priority.Medium,
        int? course = null) => assignments.Add(new Assignment
    {
        Title = "Lab report",
        CourseId = course ?? courseId,
        DueDate = due,
        Status = status,
        Priority = priority
    });

    private int[] PendingIds() =>
        service.GetPendingReminders(Now).Select(item => item.Id).ToArray();

    private void Configure(int hours, bool enabled = true) => settings.Save(new AppSettings
    {
        RemindersEnabled = enabled,
        ReminderHoursBefore = hours
    });

    // Configuration and exact time boundaries

    [Fact]
    public void Constructor_RequiresBothServices()
    {
        Assert.Throws<ArgumentNullException>(() => new ReminderService(null!, settings));
        Assert.Throws<ArgumentNullException>(() => new ReminderService(assignmentService, null!));
    }

    [Fact]
    public void DefaultWindow_IncludesBothEndpointsAcrossNewYearAndExcludesOutsideTicks()
    {
        DateTime end = new DateTime(2027, 1, 1, 15, 30, 0);
        Add(Now.AddTicks(-1));
        int start = Add(Now);
        int justAfter = Add(Now.AddTicks(1));
        int midnight = Add(new DateTime(2027, 1, 1));
        int justBeforeEnd = Add(end.AddTicks(-1));
        int atEnd = Add(end);
        Add(end.AddTicks(1));
        Add(Now.AddDays(10));

        Assert.Equal(new[] { start, justAfter, midnight, justBeforeEnd, atEnd }, PendingIds());
    }

    [Theory]
    [InlineData(1)]
    [InlineData(6)]
    [InlineData(168)]
    public void ConfiguredWindow_IncludesExactEndButNothingLater(int hours)
    {
        Configure(hours);
        var end = Now.AddHours(hours);
        int atEnd = Add(end);
        Add(end.AddTicks(1));

        Assert.Equal(new[] { atEnd }, PendingIds());
    }

    [Fact]
    public void WindowChanges_AreLoadedOnEveryCheck()
    {
        int near = Add(Now.AddMinutes(30));
        int far = Add(Now.AddHours(48));

        Configure(1);
        Assert.Equal(new[] { near }, PendingIds());
        Configure(72);
        Assert.Equal(new[] { near, far }, PendingIds());
        Configure(12);
        Assert.Equal(new[] { near }, PendingIds());
    }

    [Fact]
    public void DisablingAndReenabling_PreservesExistingReminderHistory()
    {
        int marked = Add(Now);
        int pending = Add(Now.AddHours(2));
        Assert.Equal(new[] { marked, pending }, PendingIds());
        service.MarkReminded(marked);

        Configure(24, enabled: false);
        Assert.Empty(PendingIds());
        Configure(24);
        Assert.Equal(new[] { pending }, PendingIds());
    }

    [Fact]
    public void AdvancingTime_AdmitsNewDeadlineThenExcludesItOncePast()
    {
        DateTime due = Now.AddHours(25);
        int id = Add(due);

        Assert.Empty(PendingIds());
        Assert.Equal(id, Assert.Single(service.GetPendingReminders(Now.AddHours(1))).Id);
        Assert.Empty(service.GetPendingReminders(due.AddTicks(1)));
    }

    [Fact]
    public void NearMaximumDate_WindowStopsAtLastRepresentableTick()
    {
        int id = Add(DateTime.MaxValue);

        var pending = service.GetPendingReminders(DateTime.MaxValue.AddMinutes(-1));

        Assert.Equal(id, Assert.Single(pending).Id);
    }

    [Fact]
    public void DifferentDateTimeKinds_CompareClockValuesWithoutConversion()
    {
        var local = DateTime.SpecifyKind(Now, DateTimeKind.Local);
        int id = Add(DateTime.SpecifyKind(Now, DateTimeKind.Utc));

        Assert.Equal(id, Assert.Single(service.GetPendingReminders(local)).Id);
    }

    // Eligibility and ordering

    [Fact]
    public void EmptyRepository_ReturnsNoReminders()
    {
        Assert.Empty(PendingIds());
    }

    [Fact]
    public void MixedStatuses_IncludeOnlyUnfinishedAssignmentsWithinWindow()
    {
        Add(Now.AddDays(-1), Status.Completed);
        Add(Now.AddHours(-1), Status.Open);
        int open = Add(Now.AddMinutes(30));
        Add(Now.AddHours(1), Status.Completed);
        int started = Add(Now.AddHours(2), Status.InProgress);

        Assert.Equal(new[] { open, started }, PendingIds());
    }

    [Fact]
    public void UndefinedStatus_IsCurrentlyTreatedAsUnfinished()
    {
        int id = Add(Now, (Status)999);

        Assert.Equal(new[] { id }, PendingIds());
    }

    [Fact]
    public void MissingCourseAssociation_DoesNotFilterAnOtherwiseEligibleRecord()
    {
        int id = Add(Now, course: 999);

        Assert.Equal(new[] { id }, PendingIds());
    }

    [Fact]
    public void ReverseChronologicalInput_ReturnsEarliestDeadlinesFirstAcrossCourses()
    {
        int last = Add(Now.AddHours(3), priority: Priority.High);
        int middle = Add(Now.AddHours(2), course: otherCourseId);
        int first = Add(Now.AddHours(1), priority: Priority.Low);

        Assert.Equal(new[] { first, middle, last }, PendingIds());
    }

    [Fact]
    public void EqualDeadlines_SortByIdRegardlessOfPriorityOrRepositoryOrder()
    {
        int first = Add(Now, priority: Priority.Low);
        int second = Add(Now, priority: Priority.High);
        int third = Add(Now, priority: Priority.Medium);
        assignments.ReverseReadOrder = true;

        Assert.Equal(new[] { first, second, third }, PendingIds());
    }

    // Notification history belongs to one ReminderService instance.

    [Fact]
    public void CheckingWithoutMarking_ReturnsSamePendingItemsUntilExplicitlyMarked()
    {
        int id = Add(Now);

        Assert.Equal(new[] { id }, PendingIds());
        Assert.Equal(new[] { id }, PendingIds());
        service.MarkReminded(id);
        Assert.Empty(PendingIds());
    }

    [Fact]
    public void RepeatedAndMultipleMarks_SuppressOnlyMatchingIdsEvenForIdenticalTasks()
    {
        int first = Add(Now);
        int second = Add(Now);
        int third = Add(Now);

        service.MarkReminded(second);
        service.MarkReminded(second);
        Assert.Equal(new[] { first, third }, PendingIds());
        service.MarkReminded(first);
        Assert.Equal(new[] { third }, PendingIds());
    }

    [Fact]
    public void UnknownId_CanBeMarkedBeforeTheRecordExists()
    {
        int existing = Add(Now);
        // The fake generates consecutive IDs.
        service.MarkReminded(existing + 1);
        int later = Add(Now);
        Assert.Equal(existing + 1, later);

        Assert.Equal(new[] { existing }, PendingIds());
    }

    [Fact]
    public void NewServiceInstance_HasIndependentHistory()
    {
        int id = Add(Now);
        service.MarkReminded(id);

        var fresh = new ReminderService(assignmentService, settings);

        Assert.Empty(PendingIds());
        Assert.Equal(id, Assert.Single(fresh.GetPendingReminders(Now)).Id);
    }

    [Fact]
    public void UnmarkedTask_CompletionAndReopeningAffectNextCheck()
    {
        int id = Add(Now);
        var task = assignments.GetById(id)!;
        Assert.Equal(new[] { id }, PendingIds());

        task.Status = Status.Completed;
        assignments.Update(task);
        Assert.Empty(PendingIds());
        task.Status = Status.Open;
        assignments.Update(task);
        Assert.Equal(new[] { id }, PendingIds());
    }

    [Fact]
    public void UnmarkedTask_ReschedulingIntoAndOutOfWindowAffectsNextCheck()
    {
        int id = Add(Now.AddDays(3));
        var task = assignments.GetById(id)!;
        Assert.Empty(PendingIds());

        task.DueDate = Now.AddHours(2);
        assignments.Update(task);
        Assert.Equal(new[] { id }, PendingIds());
        task.DueDate = Now.AddTicks(-1);
        assignments.Update(task);
        Assert.Empty(PendingIds());
    }

    [Fact]
    public void MarkedTask_ReschedulingDoesNotResetHistoryForTheSameId()
    {
        int id = Add(Now.AddHours(1));
        service.MarkReminded(Assert.Single(service.GetPendingReminders(Now)).Id);
        var task = assignments.GetById(id)!;
        task.DueDate = Now.AddDays(3);
        assignments.Update(task);

        // At the new deadline's 24-hour boundary only a fresh instance sees it.
        var later = Now.AddDays(2);
        var fresh = new ReminderService(assignmentService, settings);
        Assert.Empty(service.GetPendingReminders(later));
        Assert.Equal(id, Assert.Single(fresh.GetPendingReminders(later)).Id);
    }

    [Fact]
    public void ReturnedList_IsASnapshotEvenAfterDeletionAndDisablingReminders()
    {
        int id = Add(Now);
        var queued = service.GetPendingReminders(Now);

        assignments.Delete(id);
        Configure(24, enabled: false);

        Assert.Equal(id, Assert.Single(queued).Id);
        Assert.Empty(PendingIds());
    }

    [Fact]
    public void SettingsFailure_IsWrappedAndDoesNotPreventRetry()
    {
        int id = Add(Now);
        var failure = new InvalidOperationException("Settings unavailable");
        settings.LoadFailure = failure;

        var error = Assert.Throws<InvalidOperationException>(() => service.GetPendingReminders(Now));

        Assert.Equal("Could not check deadline reminders. Please try again.", error.Message);
        Assert.Same(failure, error.InnerException);
        settings.LoadFailure = null;
        Assert.Equal(new[] { id }, PendingIds());
    }
}
