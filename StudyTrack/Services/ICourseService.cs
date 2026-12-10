using StudyTrack.Models;

namespace StudyTrack.Services;

/// <summary>
/// Course operations with validation before saving.
/// </summary>
public interface ICourseService
{
    int Add(Course course);
    void Update(Course course);
    void Delete(int id);
    List<Course> GetAll();
    Course? GetById(int id);
}
