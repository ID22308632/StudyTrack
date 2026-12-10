namespace StudyTrack.Models;

/// <summary>
/// A smaller task that belongs to an assignment.
/// </summary>
public class SubTask
{
    public int Id { get; set; }
    public int AssignmentId { get; set; }
    public string Title { get; set; } = string.Empty;
    public bool IsDone { get; set; }
}
