using StudyTrack.Models;

namespace StudyTrack.Data;

/// <summary>
/// Defines the database operations available for assignments.
/// </summary>
public interface IAssignmentRepository
{
    int Add(Assignment assignment);
    void Update(Assignment assignment);
    void Delete(int id);

    // Return null when the requested assignment does not exist.
    Assignment? GetById(int id);
    List<Assignment> GetAll();
    List<Assignment> GetByCourse(int courseId);
    List<Assignment> GetByStatus(Status status);
    List<Assignment> Search(string text);

    // Include both endpoints, using the exact supplied dates and times.
    List<Assignment> GetDueBetween(DateTime startDate, DateTime endDate);
}
