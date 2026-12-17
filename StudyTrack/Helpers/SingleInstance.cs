using System.Diagnostics;

namespace StudyTrack.Helpers;

/// <summary>
/// Makes sure only one StudyTrack runs at a time, using a named Mutex that
/// Windows shares between all processes in the user's session.
/// Two running copies would both keep the database open, which blocks a restore.
/// </summary>
public sealed class SingleInstance : IDisposable
{
    /// <summary>The name every StudyTrack process uses for its Mutex.</summary>
    public const string MutexName = "StudyTrack.SingleInstance";

    /// <summary>Added to the command line when StudyTrack restarts itself, for example after a restore.</summary>
    public const string RestartArgument = "--restarted";

    /// <summary>How long a restarted StudyTrack waits for the old copy to finish closing.</summary>
    public static readonly TimeSpan RestartWait = TimeSpan.FromSeconds(15);

    private readonly Mutex mutex;

    private SingleInstance(Mutex mutex)
    {
        this.mutex = mutex;
    }

    /// <summary>
    /// A normal launch does not wait: if StudyTrack is already running it stops at once.
    /// A restart waits, because the old copy still holds the Mutex while it closes.
    /// </summary>
    public static TimeSpan GetWaitTime(string[] args)
    {
        return args.Contains(RestartArgument) ? RestartWait : TimeSpan.Zero;
    }

    /// <summary>
    /// Returns an owner object when this process may run, or null when another
    /// process already owns the Mutex. Dispose the owner when the app closes.
    /// Must be disposed on the same thread that acquired it (a Mutex rule).
    /// </summary>
    public static SingleInstance? TryAcquire(string name, TimeSpan wait)
    {
        Mutex mutex = new Mutex(initiallyOwned: false, name);
        bool acquired;

        try
        {
            acquired = mutex.WaitOne(wait);
        }
        catch (AbandonedMutexException)
        {
            // The previous owner ended without releasing it (for example it crashed).
            // Windows still hands ownership to us, so this process may run normally.
            acquired = true;
        }

        if (!acquired)
        {
            mutex.Dispose();
            return null;
        }

        return new SingleInstance(mutex);
    }

    /// <summary>
    /// Starts a new StudyTrack that waits for this one to close, then closes this one.
    /// If the new process cannot be started, the exception reaches the caller and this app keeps running.
    /// </summary>
    public static void RestartApplication()
    {
        Process.Start(new ProcessStartInfo(Application.ExecutablePath, RestartArgument)
        {
            UseShellExecute = false
        });
        Application.Exit();
    }

    public void Dispose()
    {
        mutex.ReleaseMutex();
        mutex.Dispose();
    }
}
