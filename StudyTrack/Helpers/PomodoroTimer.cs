namespace StudyTrack.Helpers;

public enum PomodoroMode
{
    Work,
    Break
}

/// <summary>
/// Counts seconds supplied by the caller. No window or clock is needed to run a round.
/// </summary>
public class PomodoroTimer
{
    private int workMinutes;
    private int breakMinutes;

    public PomodoroTimer(int workMinutes = 25, int breakMinutes = 5)
    {
        WorkMinutes = workMinutes;
        BreakMinutes = breakMinutes;
    }

    public PomodoroMode Mode { get; private set; } = PomodoroMode.Work;
    public int RemainingSeconds { get; private set; }
    public bool IsRunning { get; private set; }

    /// <summary>How much of the current work or break round has passed, from 0 to 100.</summary>
    public int ProgressPercent
    {
        get
        {
            int totalSeconds = (Mode == PomodoroMode.Work ? WorkMinutes : BreakMinutes) * 60;
            if (totalSeconds <= 0) return 0;
            return (int)Math.Round((totalSeconds - RemainingSeconds) * 100.0 / totalSeconds);
        }
    }

    public int WorkMinutes
    {
        get => workMinutes;
        set
        {
            ValidateLength(value);
            workMinutes = value;
            if (Mode == PomodoroMode.Work) RemainingSeconds = value * 60;
        }
    }

    public int BreakMinutes
    {
        get => breakMinutes;
        set
        {
            ValidateLength(value);
            breakMinutes = value;
            if (Mode == PomodoroMode.Break) RemainingSeconds = value * 60;
        }
    }

    public event Action<PomodoroMode>? SessionCompleted;

    public void Start()
    {
        IsRunning = true;
    }

    public void Pause()
    {
        IsRunning = false;
    }

    public void Reset()
    {
        IsRunning = false;
        Mode = PomodoroMode.Work;
        RemainingSeconds = WorkMinutes * 60;
    }

    public void Tick()
    {
        if (!IsRunning) return;

        RemainingSeconds--;
        if (RemainingSeconds > 0) return;

        // Start the break automatically, but wait for Start before the next work session.
        PomodoroMode completedMode = Mode;
        if (completedMode == PomodoroMode.Work)
        {
            Mode = PomodoroMode.Break;
            RemainingSeconds = BreakMinutes * 60;
        }
        else
        {
            Reset();
        }

        SessionCompleted?.Invoke(completedMode);
    }

    private void ValidateLength(int minutes)
    {
        if (IsRunning) throw new ValidationException("Pause the timer before changing its length.");
        if (minutes < 1 || minutes > 600)
            throw new ValidationException("Choose a length between 1 and 600 minutes.");
    }
}
