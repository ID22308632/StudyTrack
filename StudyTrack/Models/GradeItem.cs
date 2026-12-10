namespace StudyTrack.Models;

/// <summary>
/// A graded item and its contribution to a course's final grade.
/// </summary>
public class GradeItem
{
    public int Id { get; set; }
    public int CourseId { get; set; }
    public string Name { get; set; } = string.Empty;
    public double ScoreObtained { get; set; }
    public double MaxScore { get; set; }
    public double WeightPercent { get; set; }
}
