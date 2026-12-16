using StudyTrack.Data;
using StudyTrack.Models;

namespace StudyTrack.Tests.Fakes;

internal class FakeCourseRepository : ICourseRepository
{
    private readonly List<Course> courses = new();
    private int nextId = 1;

    public int Add(Course course)
    {
        Course stored = Copy(course);
        stored.Id = nextId++;
        courses.Add(stored);
        return stored.Id;
    }

    public void Update(Course course)
    {
        int index = courses.FindIndex(item => item.Id == course.Id);
        if (index >= 0) courses[index] = Copy(course);
    }

    public Exception? DeleteFailure { get; set; }

    public void Delete(int id)
    {
        if (DeleteFailure != null) throw DeleteFailure;

        courses.RemoveAll(course => course.Id == id);
    }

    public Course? GetById(int id)
    {
        Course? course = courses.Find(item => item.Id == id);
        return course == null ? null : Copy(course);
    }

    public List<Course> GetAll() => courses.Select(Copy).ToList();

    // Editing a retrieved course should only change stored data after Update.
    private static Course Copy(Course course) => new Course
    {
        Id = course.Id,
        Name = course.Name,
        Code = course.Code,
        Instructor = course.Instructor,
        Credits = course.Credits,
        ColorHex = course.ColorHex
    };
}
