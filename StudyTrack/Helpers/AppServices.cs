using StudyTrack.Data;
using StudyTrack.Services;

namespace StudyTrack.Helpers;

/// <summary>
/// Creates shared repositories and services for the application.
/// </summary>
public static class AppServices
{
    // Static get-only properties create each repository once and reuse it.
    public static ICourseRepository CourseRepository { get; } = new CourseRepository();
    public static IAssignmentRepository AssignmentRepository { get; } = new AssignmentRepository();
    public static ISubTaskRepository SubTaskRepository { get; } = new SubTaskRepository();
    public static IGradeRepository GradeRepository { get; } = new GradeRepository();
    public static IStudySessionRepository StudySessionRepository { get; } = new StudySessionRepository();

    // Services receive the same repository instances listed above.
    public static ICourseService CourseService { get; } = new CourseService(CourseRepository);
    public static IAssignmentService AssignmentService { get; } = new AssignmentService(
        AssignmentRepository, CourseRepository, SubTaskRepository);
    public static IGradeService GradeService { get; } = new GradeService(GradeRepository, CourseRepository);
    public static IStudySessionService StudySessionService { get; } = new StudySessionService(
        StudySessionRepository, CourseRepository);
    public static IStatsService StatsService { get; } = new StatsService(
        AssignmentRepository, CourseRepository, StudySessionRepository);
    public static ISettingsService SettingsService { get; } = new SettingsService();
    public static IReminderService ReminderService { get; } = new ReminderService(AssignmentService, SettingsService);
    public static IDataTransferService DataTransferService { get; } = new DataTransferService(AssignmentService, CourseService);
    public static IBackupService BackupService { get; } = new BackupService();

    /// <summary>
    /// Called once from Program before the main form opens to prepare the database.
    /// </summary>
    public static void Initialize()
    {
        DatabaseHelper.Initialize();
    }
}
