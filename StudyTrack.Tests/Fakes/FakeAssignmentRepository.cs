using StudyTrack.Data;
using StudyTrack.Models;

namespace StudyTrack.Tests.Fakes;

internal class FakeAssignmentRepository : IAssignmentRepository
{
    private readonly List<Assignment> assignments = new();
    private readonly FakeSubTaskRepository subTasks;
    private int nextId = 1;

    public FakeAssignmentRepository(FakeSubTaskRepository subTasks)
    {
        this.subTasks = subTasks;
    }

    public int AddAttempts { get; private set; }
    public int UpdateAttempts { get; private set; }
    public int? LastDeleteId { get; private set; }
    public string? LastSearchText { get; private set; }
    public Exception? AddFailure { get; set; }
    public Exception? DeleteFailure { get; set; }
    public bool ReverseReadOrder { get; set; }

    public int Add(Assignment assignment)
    {
        AddAttempts++;
        if (AddFailure != null) throw AddFailure;

        Assignment stored = Copy(assignment);
        stored.Id = nextId++;
        assignments.Add(stored);
        return stored.Id;
    }

    public void Update(Assignment assignment)
    {
        UpdateAttempts++;
        int index = assignments.FindIndex(item => item.Id == assignment.Id);
        if (index >= 0) assignments[index] = Copy(assignment);
    }

    public void Delete(int id)
    {
        LastDeleteId = id;
        if (DeleteFailure != null) throw DeleteFailure;

        // Model the database cascade only when the parent was successfully deleted.
        if (assignments.RemoveAll(item => item.Id == id) > 0)
            subTasks.DeleteByAssignment(id);
    }

    public Assignment? GetById(int id)
    {
        Assignment? item = assignments.Find(assignment => assignment.Id == id);
        return item == null ? null : Copy(item);
    }

    public List<Assignment> GetAll()
    {
        var result = assignments.Select(Copy).ToList();
        if (ReverseReadOrder) result.Reverse();
        return result;
    }

    public List<Assignment> GetByCourse(int courseId) =>
        assignments.Where(item => item.CourseId == courseId).Select(Copy).ToList();

    public List<Assignment> GetByStatus(Status status) =>
        assignments.Where(item => item.Status == status).Select(Copy).ToList();

    public List<Assignment> Search(string text)
    {
        LastSearchText = text;
        return assignments.Where(item => item.Title.Contains(text, StringComparison.OrdinalIgnoreCase)
            || item.Description.Contains(text, StringComparison.OrdinalIgnoreCase)).Select(Copy).ToList();
    }

    public List<Assignment> GetDueBetween(DateTime startDate, DateTime endDate) =>
        assignments.Where(item => item.DueDate >= startDate && item.DueDate <= endDate).Select(Copy).ToList();

    // Keep edits separate from stored values until the service calls Update.
    private static Assignment Copy(Assignment item) => new Assignment
    {
        Id = item.Id,
        Title = item.Title,
        Description = item.Description,
        CourseId = item.CourseId,
        DueDate = item.DueDate,
        Priority = item.Priority,
        Category = item.Category,
        Status = item.Status,
        EstimatedHours = item.EstimatedHours,
        CompletedDate = item.CompletedDate
    };
}
