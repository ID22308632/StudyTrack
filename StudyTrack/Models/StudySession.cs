namespace StudyTrack.Models;

/// <summary>
/// A period of study time recorded for a course.
/// </summary>
public class StudySession
{
    public int Id { get; set; }
    public int CourseId { get; set; }
    public DateTime StartTime { get; set; }
    public int DurationMinutes { get; set; }
}
