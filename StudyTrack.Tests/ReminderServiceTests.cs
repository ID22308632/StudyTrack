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
        service.MarkReminded(marked, Now);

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
        service.MarkReminded(id, Now);
        Assert.Empty(PendingIds());
    }

    [Fact]
    public void RepeatedAndMultipleMarks_SuppressOnlyMatchingIdsEvenForIdenticalTasks()
    {
        int first = Add(Now);
        int second = Add(Now);
        int third = Add(Now);

        service.MarkReminded(second, Now);
        service.MarkReminded(second, Now);
        Assert.Equal(new[] { first, third }, PendingIds());
        service.MarkReminded(first, Now);
        Assert.Equal(new[] { third }, PendingIds());
    }

    [Fact]
    public void UnknownId_CanBeMarkedBeforeTheRecordExists()
    {
        int existing = Add(Now);
        // The fake generates consecutive IDs.
        service.MarkReminded(existing + 1, Now);
        int later = Add(Now);
        Assert.Equal(existing + 1, later);

        Assert.Equal(new[] { existing }, PendingIds());
    }

    [Fact]
    public void NewServiceInstance_HasIndependentHistory()
    {
        int id = Add(Now);
        service.MarkReminded(id, Now);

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
    public void MarkedTask_RescheduledOutsideWindowReturnsWhenNewDeadlineEntersWindow()
    {
        int id = Add(Now.AddHours(1));
        var original = Assert.Single(service.GetPendingReminders(Now));
        service.MarkReminded(original.Id, original.DueDate);
        var task = assignments.GetById(id)!;
        task.DueDate = Now.AddDays(3);
        assignments.Update(task);

        Assert.Empty(PendingIds());
        var later = Now.AddDays(2);
        var current = Assert.Single(service.GetPendingReminders(later));
        Assert.Equal(id, current.Id);
        Assert.Equal(task.DueDate, current.DueDate);
        service.MarkReminded(current.Id, current.DueDate);
        Assert.Empty(service.GetPendingReminders(later));
    }

    [Fact]
    public void MarkedTask_EligibleDeadlineChangeAllowsOneNewReminder()
    {
        int id = Add(Now);
        service.MarkReminded(id, Now);
        var task = assignments.GetById(id)!;
        task.DueDate = Now.AddTicks(1);
        assignments.Update(task);

        var changed = Assert.Single(service.GetPendingReminders(Now));
        Assert.Equal(task.DueDate, changed.DueDate);
        service.MarkReminded(changed.Id, changed.DueDate);
        Assert.Empty(PendingIds());
    }

    [Fact]
    public void ReturningToOriginalDeadline_DependsOnLastNotificationNotLastEdit()
    {
        int id = Add(Now);
        service.MarkReminded(id, Now);
        var task = assignments.GetById(id)!;
        DateTime later = Now.AddHours(1);

        task.DueDate = later;
        assignments.Update(task);
        Assert.Equal(new[] { id }, PendingIds());
        task.DueDate = Now;
        assignments.Update(task);
        Assert.Empty(PendingIds());

        // Once the other deadline was notified, returning to the first is a new change.
        task.DueDate = later;
        assignments.Update(task);
        service.MarkReminded(id, later);
        task.DueDate = Now;
        assignments.Update(task);
        Assert.Equal(new[] { id }, PendingIds());
    }

    [Fact]
    public void MarkingAnOldSnapshot_DoesNotSuppressTheUpdatedDeadline()
    {
        int id = Add(Now);
        var notified = Assert.Single(service.GetPendingReminders(Now));
        var task = assignments.GetById(id)!;
        task.DueDate = Now.AddHours(3);
        assignments.Update(task);

        service.MarkReminded(notified.Id, notified.DueDate);

        Assert.Equal(task.DueDate, Assert.Single(service.GetPendingReminders(Now)).DueDate);
    }

    [Fact]
    public void ReopeningWithSameDeadline_DoesNotRepeatAnExistingReminder()
    {
        int id = Add(Now);
        service.MarkReminded(id, Now);
        var task = assignments.GetById(id)!;
        task.Status = Status.Completed;
        assignments.Update(task);
        Assert.Empty(PendingIds());

        task.Status = Status.Open;
        assignments.Update(task);

        Assert.Empty(PendingIds());
    }

    // Revalidation uses the original queue only to identify the deadlines to keep.

    [Fact]
    public void Revalidate_UsesFreshDetailsButDefersNewAndRescheduledDeadlines()
    {
        int keep = Add(Now.AddHours(1));
        int moved = Add(Now.AddHours(2));
        var queued = service.GetPendingReminders(Now);
        var edited = assignments.GetById(keep)!;
        edited.Title = "Updated title";
        edited.CourseId = otherCourseId;
        assignments.Update(edited);
        var changed = assignments.GetById(moved)!;
        changed.DueDate = Now.AddHours(3);
        assignments.Update(changed);
        int added = Add(Now.AddHours(4));

        var current = Assert.Single(service.RevalidateQueuedReminders(queued, Now));

        Assert.Equal(keep, current.Id);
        Assert.Equal("Updated title", current.Title);
        Assert.Equal(otherCourseId, current.CourseId);
        Assert.Equal(new[] { keep, moved, added }, PendingIds());
    }

    [Fact]
    public void Revalidate_RemovesDeletedCompletedExpiredAndAlreadyRemindedItems()
    {
        Add(Now);
        int deleted = Add(Now.AddMinutes(1));
        int completed = Add(Now.AddMinutes(2));
        int marked = Add(Now.AddMinutes(3));
        int keep = Add(Now.AddMinutes(4));
        var queued = service.GetPendingReminders(Now);

        assignments.Delete(deleted);
        var task = assignments.GetById(completed)!;
        task.Status = Status.Completed;
        assignments.Update(task);
        service.MarkReminded(marked, Now.AddMinutes(3));

        var current = service.RevalidateQueuedReminders(queued, Now.AddSeconds(6));

        Assert.Equal(keep, Assert.Single(current).Id);
        Assert.Empty(service.RevalidateQueuedReminders(queued, Now.AddMinutes(5)));
    }

    [Fact]
    public void Revalidate_UsesLatestWindowAndDisabledSettingWithoutMarkingSkippedItems()
    {
        int near = Add(Now.AddMinutes(10));
        int far = Add(Now.AddHours(2));
        var queued = service.GetPendingReminders(Now);

        Configure(1);
        Assert.Equal(near, Assert.Single(service.RevalidateQueuedReminders(queued, Now)).Id);
        Configure(24, enabled: false);
        Assert.Empty(service.RevalidateQueuedReminders(queued, Now));
        Configure(24);
        Assert.Equal(new[] { near, far }, PendingIds());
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

    // "Due now" alerts at the due time

    private int[] DueNowIds(DateTime now) =>
        service.GetDueNowAlerts(now).Select(item => item.Id).ToArray();

    [Fact]
    public void DueNow_IncludesDeadlinesFromTheGracePeriodUpToNowOnly()
    {
        Add(Now.AddTicks(1));
        int atNow = Add(Now);
        int oneMinuteAgo = Add(Now.AddMinutes(-1));
        int atGraceStart = Add(Now - ReminderService.DueAlertGracePeriod);
        Add(Now - ReminderService.DueAlertGracePeriod - TimeSpan.FromTicks(1));
        Add(Now.AddHours(-3));

        Assert.Equal(new[] { atGraceStart, oneMinuteAgo, atNow }, DueNowIds(Now));
    }

    [Fact]
    public void DueNow_ArrivesWhenTheClockReachesTheDeadline()
    {
        // The lab5 case: due at 23:09, so nothing at 23:07 but an alert at 23:09.
        DateTime due = new DateTime(2026, 12, 17, 23, 9, 0);
        int id = Add(due);

        Assert.Empty(DueNowIds(due.AddMinutes(-2)));
        Assert.Equal(new[] { id }, DueNowIds(due));
        Assert.Equal(new[] { id }, DueNowIds(due.AddSeconds(15)));
    }

    [Fact]
    public void DueNow_SkipsCompletedWorkAndDisabledReminders()
    {
        Add(Now, Status.Completed);
        int open = Add(Now, Status.Open);
        int inProgress = Add(Now, Status.InProgress);
        Assert.Equal(new[] { open, inProgress }, DueNowIds(Now));

        Configure(24, enabled: false);
        Assert.Empty(DueNowIds(Now));
    }

    [Fact]
    public void DueNow_IsShownOncePerDeadlineAndAgainAfterRescheduling()
    {
        int id = Add(Now);
        service.MarkDueAlerted(id, Now);
        Assert.Empty(DueNowIds(Now.AddSeconds(15)));

        // Moving the deadline later gives one new alert when the new time arrives.
        DateTime later = Now.AddMinutes(30);
        Assignment assignment = assignments.GetById(id)!;
        assignment.DueDate = later;
        assignments.Update(assignment);
        Assert.Equal(new[] { id }, DueNowIds(later));
    }

    [Fact]
    public void DueNow_AndEarlyReminderAreTrackedSeparately()
    {
        int id = Add(Now.AddMinutes(1));

        // The early reminder does not stop the alert at the due time...
        service.MarkReminded(id, Now.AddMinutes(1));
        Assert.Equal(new[] { id }, DueNowIds(Now.AddMinutes(1)));

        // ...and the due-time alert does not hide an early reminder for the same deadline.
        int other = Add(Now.AddMinutes(1));
        service.MarkDueAlerted(other, Now.AddMinutes(1));
        Assert.Contains(other, PendingIds());
    }

    [Fact]
    public void DueNow_RevalidateDropsCompletedAndAlreadyAlertedItems()
    {
        int done = Add(Now);
        int alerted = Add(Now);
        int stillDue = Add(Now);
        List<Assignment> queued = service.GetDueNowAlerts(Now);

        Assignment completed = assignments.GetById(done)!;
        completed.Status = Status.Completed;
        assignments.Update(completed);
        service.MarkDueAlerted(alerted, Now);
        int added = Add(Now);

        // New items wait for the next check, like the early reminders.
        Assert.Equal(new[] { stillDue }, service.RevalidateQueuedDueAlerts(queued, Now)
            .Select(item => item.Id).ToArray());
        Assert.Contains(added, DueNowIds(Now));
    }

    [Fact]
    public void DueNow_SettingsFailureIsWrapped()
    {
        settings.LoadFailure = new InvalidOperationException("Settings unavailable");

        var error = Assert.Throws<InvalidOperationException>(() => service.GetDueNowAlerts(Now));

        Assert.Equal("Could not check due assignments. Please try again.", error.Message);
    }

    [Fact]
    public void DueNow_NearMinimumDateDoesNotOverflow()
    {
        int id = Add(DateTime.MinValue);

        Assert.Equal(new[] { id }, DueNowIds(DateTime.MinValue.AddMinutes(1)));
    }
}
