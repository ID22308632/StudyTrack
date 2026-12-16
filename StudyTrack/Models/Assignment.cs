namespace StudyTrack.Models;

/// <summary>
/// An assignment for a course, including its deadline and progress.
/// </summary>
public class Assignment
{
    public const int MaxEstimatedHours = 1_000_000;

    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public int CourseId { get; set; }
    public DateTime DueDate { get; set; }
    public Priority Priority { get; set; }
    public Category Category { get; set; }
    public Status Status { get; set; }
    public double EstimatedHours { get; set; }
    public DateTime? CompletedDate { get; set; }
}
