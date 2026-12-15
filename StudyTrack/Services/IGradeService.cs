using StudyTrack.Models;

namespace StudyTrack.Services;

/// <summary>
/// Grade-item operations and estimates based on the entered grades.
/// </summary>
public interface IGradeService
{
    int Add(GradeItem gradeItem);
    void Update(GradeItem gradeItem);
    void Delete(int id);
    List<GradeItem> GetAll();
    GradeItem? GetById(int id);

    // Normalize by the total entered weight; return 0 when there is no positive weight.
    double GetCurrentAverage(int courseId);

    // Return null only when no grade items have been entered.
    double? GetCurrentAverageOrNull(int courseId);

    // Entered grades represent non-final coursework. A result above 100 is unreachable.
    double GetNeededOnFinal(int courseId, double finalWeightPercent, double targetPercent);

    // Estimate using 90/80/70/60 percent bands for 4/3/2/1 points, weighted by credits.
    double GetOverallGpa();
}
