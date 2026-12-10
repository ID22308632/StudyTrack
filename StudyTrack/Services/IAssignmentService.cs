using StudyTrack.Models;

namespace StudyTrack.Services;

/// <summary>
/// Assignment validation, urgency calculations, and subtask operations.
/// </summary>
public interface IAssignmentService
{
    int Add(Assignment assignment);
    void Update(Assignment assignment);
    void Delete(int id);
    List<Assignment> GetAll();
    Assignment? GetById(int id);
    List<Assignment> Search(string text);
    List<Assignment> GetByCourse(int courseId);
    List<Assignment> GetByStatus(Status status);
    List<Assignment> GetDueBetween(DateTime startDate, DateTime endDate);

    string GetUrgencyLabel(Assignment assignment);
    int GetPriorityScore(Assignment assignment);
    List<Assignment> GetSortedByUrgency();
    void MarkCompleted(int assignmentId);

    double GetSubTaskProgress(int assignmentId);
    int AddSubTask(SubTask subTask);
    void ToggleSubTask(int subTaskId);
    void DeleteSubTask(int subTaskId);
}
