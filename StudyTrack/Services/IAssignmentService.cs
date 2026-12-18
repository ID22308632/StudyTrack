using StudyTrack.Models;

namespace StudyTrack.Services;

/// <summary>
/// Assignment validation, urgency calculations, and subtask operations.
/// </summary>
public interface IAssignmentService
{
    Assignment CreateNewAssignment();
    Dictionary<string, string> GetValidationErrors(Assignment assignment, bool isNew);
    int Add(Assignment assignment, bool isImport = false);
    int AddWithSubTasks(Assignment assignment, List<SubTask> subTasks);
    void Update(Assignment assignment);
    void Delete(int id);
    List<Assignment> GetAll();
    Assignment? GetById(int id);
    List<Assignment> Search(string text);
    List<Assignment> GetByCourse(int courseId);
    List<Assignment> GetByStatus(Status status);
    List<Assignment> GetDueBetween(DateTime startDate, DateTime endDate);

    string GetUrgencyLabel(Assignment assignment);

    // Calendar days until the deadline: 0 today, 1 tomorrow, negative when overdue.
    int GetDaysUntilDue(Assignment assignment, DateTime today);
    int GetPriorityScore(Assignment assignment);
    List<Assignment> GetSortedByUrgency();
    void MarkCompleted(int assignmentId);

    double GetSubTaskProgress(int assignmentId);
    List<SubTask> GetSubTasks(int assignmentId);
    void ValidateSubTaskTitle(string title);
    int AddSubTask(SubTask subTask);
    void ToggleSubTask(int subTaskId);
    void DeleteSubTask(int subTaskId);
}
