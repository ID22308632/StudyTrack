using StudyTrack.Models;

namespace StudyTrack.Data;

/// <summary>
/// Defines database operations for an assignment's subtasks.
/// </summary>
public interface ISubTaskRepository
{
    int Add(SubTask subTask);
    void Update(SubTask subTask);
    void Delete(int id);
    SubTask? GetById(int id);
    List<SubTask> GetAll();
    List<SubTask> GetByAssignment(int assignmentId);
}
