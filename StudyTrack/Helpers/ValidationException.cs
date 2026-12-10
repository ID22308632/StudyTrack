namespace StudyTrack.Helpers;

/// <summary>
/// Reports a clear message when service input fails a validation rule.
/// </summary>
public class ValidationException : Exception
{
    public ValidationException(string message) : base(message)
    {
    }
}
