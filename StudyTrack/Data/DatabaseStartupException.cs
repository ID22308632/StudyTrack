namespace StudyTrack.Data;

/// <summary>
/// Reports that the database could not be opened or prepared when StudyTrack starts.
/// Startup code catches this type to show a friendly message instead of crashing.
/// </summary>
public class DatabaseStartupException : InvalidOperationException
{
    /// <summary>The database file StudyTrack tried to use.</summary>
    public string DatabasePath { get; }

    /// <summary>A short explanation taken from the original error, such as "file is not a database".</summary>
    public string Reason { get; }

    public DatabaseStartupException(string databasePath, Exception innerException)
        : base($"Could not open the StudyTrack database at '{databasePath}'. {innerException.GetBaseException().Message}",
            innerException)
    {
        DatabasePath = databasePath;

        // The deepest exception holds the real cause (for example a SqliteException or IOException).
        Reason = innerException.GetBaseException().Message;
    }
}
