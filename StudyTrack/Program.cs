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

        // Create the database and seed it only when it is empty.
        Data.DatabaseHelper.Initialize();

        Application.Run(new Forms.MainForm());
    }
}
