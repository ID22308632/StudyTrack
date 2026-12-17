namespace StudyTrack;

static class Program
{
    /// <summary>
    ///  The main entry point for the application.
    /// </summary>
    [STAThread]
    static void Main(string[] args)
    {
        // Set up Windows Forms and open the main application window.
        ApplicationConfiguration.Initialize();

        // Only one StudyTrack may run at a time, so the database is never open twice.
        // This check comes before anything opens the database. After a restore the new
        // copy waits briefly for the old one to close; a normal second launch does not wait.
        using Helpers.SingleInstance? instance = Helpers.SingleInstance.TryAcquire(
            Helpers.SingleInstance.MutexName, Helpers.SingleInstance.GetWaitTime(args));
        if (instance == null)
        {
            MessageBox.Show(
                "StudyTrack is already running. Check the system tray.",
                "StudyTrack",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
            return;
        }

        // Prepare the database and shared services before opening the main window.
        try
        {
            Helpers.AppServices.Initialize();
        }
        catch (Data.DatabaseStartupException exception)
        {
            // StudyTrack cannot work without its database, so explain the problem and close.
            // Only database startup failures are caught here; any other error is still reported.
            System.Diagnostics.Debug.WriteLine(exception);
            MessageBox.Show(
                "StudyTrack couldn't open its database, so it will close now.\n\n" +
                $"File: {exception.DatabasePath}\n" +
                $"Reason: {exception.Reason}\n\n" +
                "Check that this file is a StudyTrack database and that the folder can be written to, " +
                "or replace the file with a backup copy. Then start StudyTrack again.",
                "StudyTrack - database error",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
            return;
        }

        Helpers.ThemeManager.SetTheme(Helpers.AppServices.SettingsService.Load().Theme);

        Application.Run(new Forms.MainForm());
    }
}
