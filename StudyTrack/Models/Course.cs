namespace StudyTrack.Models;

/// <summary>
/// A university course and its basic details.
/// </summary>
public class Course
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Code { get; set; } = string.Empty;
    public string Instructor { get; set; } = string.Empty;
    public int Credits { get; set; }
    public string ColorHex { get; set; } = string.Empty;
}
