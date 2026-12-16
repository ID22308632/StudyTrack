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
        Helpers.ThemeManager.SetTheme(Helpers.AppServices.SettingsService.Load().Theme);

        Application.Run(new Forms.MainForm());
    }
}
