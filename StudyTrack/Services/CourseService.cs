using System.Text.RegularExpressions;
using StudyTrack.Data;
using StudyTrack.Helpers;
using StudyTrack.Models;

namespace StudyTrack.Services;

/// <summary>
/// Validates course details and delegates storage to the course repository.
/// </summary>
public class CourseService : ICourseService
{
    private readonly ICourseRepository courseRepository;

    public CourseService(ICourseRepository courseRepository)
    {
        this.courseRepository = courseRepository ?? throw new ArgumentNullException(nameof(courseRepository));
    }

    public int Add(Course course)
    {
        Validate(course);
        return courseRepository.Add(course);
    }

    public void Update(Course course)
    {
        Validate(course);
        courseRepository.Update(course);
    }

    public void Delete(int id)
    {
        courseRepository.Delete(id);
    }

    public List<Course> GetAll()
    {
        return courseRepository.GetAll();
    }

    public Course? GetById(int id)
    {
        return courseRepository.GetById(id);
    }

    /// <summary>
    /// Returns every field error so the dialog can show messages beside the inputs.
    /// </summary>
    public Dictionary<string, string> GetValidationErrors(Course course)
    {
        Dictionary<string, string> errors = new Dictionary<string, string>();
        if (course is null)
        {
            errors[nameof(Course)] = "A course is required.";
            return errors;
        }

        if (string.IsNullOrWhiteSpace(course.Name))
        {
            errors[nameof(Course.Name)] = "Course name cannot be empty.";
        }

        if (course.Credits < 0)
        {
            errors[nameof(Course.Credits)] = "Course credits must be 0 or greater.";
        }

        // Require exactly a # followed by six hexadecimal characters.
        if (!Regex.IsMatch(course.ColorHex ?? string.Empty, @"\A#[0-9a-fA-F]{6}\z"))
        {
            errors[nameof(Course.ColorHex)] = "Course color must use the format #RRGGBB, for example #3B82F6.";
        }

        return errors;
    }

    private void Validate(Course course)
    {
        Dictionary<string, string> errors = GetValidationErrors(course);
        if (errors.Count > 0)
        {
            throw new ValidationException(string.Join(Environment.NewLine, errors.Values));
        }
    }
}
