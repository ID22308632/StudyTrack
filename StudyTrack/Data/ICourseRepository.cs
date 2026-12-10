using StudyTrack.Models;

namespace StudyTrack.Data;

/// <summary>
/// Defines the database operations available for courses.
/// </summary>
public interface ICourseRepository
{
    int Add(Course course);
    void Update(Course course);
    void Delete(int id);

    // Returns null when the course does not exist.
    Course? GetById(int id);
    List<Course> GetAll();
}
