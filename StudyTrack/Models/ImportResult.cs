namespace StudyTrack.Models;

/// <summary>
/// Counts successfully saved and skipped assignments, with reasons for the user.
/// </summary>
public class ImportResult
{
    public int ImportedCount { get; internal set; }

    // Rows skipped because of an error, such as an unknown course or a bad date.
    public int SkippedCount { get; internal set; }

    // Valid rows skipped because the same assignment already exists.
    public int DuplicateCount { get; internal set; }
    public List<string> Messages { get; } = new List<string>();
}
