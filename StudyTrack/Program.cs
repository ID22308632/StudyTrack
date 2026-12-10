namespace StudyTrack;

static class Program
{
    /// <summary>
    ///  The main entry point for the application.
    /// </summary>
    [STAThread]
    static void Main()
    {
        // Set up Windows Forms and open the main application window.
        ApplicationConfiguration.Initialize();

        // Prepare the database and shared services before opening the main window.
        Helpers.AppServices.Initialize();

        Application.Run(new Forms.MainForm());
    }
}
