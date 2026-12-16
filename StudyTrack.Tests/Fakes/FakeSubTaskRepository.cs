using StudyTrack.Data;
using StudyTrack.Models;

namespace StudyTrack.Tests.Fakes;

internal class FakeSubTaskRepository : ISubTaskRepository
{
    private readonly List<SubTask> subTasks = new();
    private int nextId = 1;

    public int AddAttempts { get; private set; }
    public int? FailOnAddAttempt { get; set; }
    public Exception AddFailure { get; } = new InvalidOperationException("Subtask insert failed.");

    public int Add(SubTask subTask)
    {
        AddAttempts++;
        if (AddAttempts == FailOnAddAttempt) throw AddFailure;

        SubTask stored = Copy(subTask);
        stored.Id = nextId++;
        subTasks.Add(stored);
        return stored.Id;
    }

    public void Update(SubTask subTask)
    {
        int index = subTasks.FindIndex(item => item.Id == subTask.Id);
        if (index >= 0) subTasks[index] = Copy(subTask);
    }

    public void Delete(int id) => subTasks.RemoveAll(item => item.Id == id);

    public void DeleteByAssignment(int assignmentId) =>
        subTasks.RemoveAll(item => item.AssignmentId == assignmentId);

    public SubTask? GetById(int id)
    {
        SubTask? item = subTasks.Find(subTask => subTask.Id == id);
        return item == null ? null : Copy(item);
    }

    public List<SubTask> GetAll() => subTasks.Select(Copy).ToList();

    public List<SubTask> GetByAssignment(int assignmentId) =>
        subTasks.Where(item => item.AssignmentId == assignmentId).Select(Copy).ToList();

    private static SubTask Copy(SubTask item) => new SubTask
    {
        Id = item.Id,
        AssignmentId = item.AssignmentId,
        Title = item.Title,
        IsDone = item.IsDone
    };
}
