using StudyTrack.Models;

namespace StudyTrack.Data;

/// <summary>
/// Defines the database operations available for grade items.
/// </summary>
public interface IGradeRepository
{
    int Add(GradeItem gradeItem);
    void Update(GradeItem gradeItem);
    void Delete(int id);

    // Returns null when the grade item does not exist.
    GradeItem? GetById(int id);
    List<GradeItem> GetAll();
    List<GradeItem> GetByCourse(int courseId);
}
