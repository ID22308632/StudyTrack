using StudyTrack.Helpers;

namespace StudyTrack.Tests;

public class SingleInstanceTests
{
    // Each test uses its own Mutex name so tests never affect each other or a running StudyTrack.
    private readonly string name = "StudyTrack.Tests." + Guid.NewGuid().ToString("N");

    // A Mutex can be re-entered by the thread that owns it, so a "second launch"
    // must try from a different thread, just as a second process would.
    private static T OnOtherThread<T>(Func<T> action)
    {
        T result = default!;
        Thread thread = new Thread(() => result = action());
        thread.Start();
        thread.Join();
        return result;
    }

    private bool OtherLaunchCanRun(TimeSpan wait) => OnOtherThread(() =>
    {
        using SingleInstance? other = SingleInstance.TryAcquire(name, wait);
        return other != null;
    });

    [Fact]
    public void SecondLaunchIsRefusedWhileTheFirstIsRunning()
    {
        using (SingleInstance? first = SingleInstance.TryAcquire(name, TimeSpan.Zero))
        {
            Assert.NotNull(first);
            Assert.False(OtherLaunchCanRun(TimeSpan.Zero));
        }

        // After the first copy closes, StudyTrack can be started again.
        Assert.True(OtherLaunchCanRun(TimeSpan.Zero));
    }

    [Fact]
    public void RestartedLaunchWaitsForTheOldCopyToClose()
    {
        using ManualResetEventSlim waiting = new ManualResetEventSlim();
        SingleInstance? oldCopy = SingleInstance.TryAcquire(name, TimeSpan.Zero);
        Assert.NotNull(oldCopy);

        // The restarted copy starts while the old one is still closing.
        bool restartedRan = false;
        Thread restarted = new Thread(() =>
        {
            waiting.Set();
            using SingleInstance? instance = SingleInstance.TryAcquire(name, SingleInstance.RestartWait);
            restartedRan = instance != null;
        });
        restarted.Start();
        waiting.Wait();
        Thread.Sleep(200);

        oldCopy.Dispose();
        restarted.Join();

        Assert.True(restartedRan);
    }

    [Fact]
    public void LaunchAfterACrashedCopyStillRuns()
    {
        // The first copy ends without releasing the Mutex, as if it crashed.
        bool crashedCopyRan = OnOtherThread(() => SingleInstance.TryAcquire(name, TimeSpan.Zero) != null);
        Assert.True(crashedCopyRan);

        // Windows marks the Mutex as abandoned only once the crashed thread has fully exited,
        // which can be a moment after Join() returns. A real relaunch comes after the crashed
        // process is gone, so allow a short wait here. It ends as soon as the Mutex is abandoned.
        using SingleInstance? next = SingleInstance.TryAcquire(name, TimeSpan.FromSeconds(5));
        Assert.NotNull(next);
    }

    [Fact]
    public void OnlyARestartWaitsForTheMutex()
    {
        Assert.Equal(TimeSpan.Zero, SingleInstance.GetWaitTime(Array.Empty<string>()));
        Assert.Equal(TimeSpan.Zero, SingleInstance.GetWaitTime(new[] { "--other" }));
        Assert.Equal(SingleInstance.RestartWait, SingleInstance.GetWaitTime(new[] { SingleInstance.RestartArgument }));
        Assert.True(SingleInstance.RestartWait > TimeSpan.Zero);
    }
}
