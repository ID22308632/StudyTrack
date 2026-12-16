namespace StudyTrack.Models;

/// <summary>
/// Counts successfully saved and skipped assignments, with reasons for the user.
/// </summary>
public class ImportResult
{
    public int ImportedCount { get; internal set; }
    public int SkippedCount { get; internal set; }
    public List<string> Messages { get; } = new List<string>();
}
