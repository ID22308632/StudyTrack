using StudyTrack.Data;
using StudyTrack.Helpers;
using StudyTrack.Models;

namespace StudyTrack.Services;

/// <summary>
/// Validates grade items and calculates weighted grade estimates.
/// </summary>
public class GradeService : IGradeService
{
    private readonly IGradeRepository gradeRepository;
    private readonly ICourseRepository courseRepository;

    public GradeService(IGradeRepository gradeRepository, ICourseRepository courseRepository)
    {
        this.gradeRepository = gradeRepository ?? throw new ArgumentNullException(nameof(gradeRepository));
        this.courseRepository = courseRepository ?? throw new ArgumentNullException(nameof(courseRepository));
    }

    public int Add(GradeItem gradeItem)
    {
        Validate(gradeItem);
        return gradeRepository.Add(gradeItem);
    }

    public void Update(GradeItem gradeItem)
    {
        Validate(gradeItem);
        gradeRepository.Update(gradeItem);
    }

    public void Delete(int id)
    {
        gradeRepository.Delete(id);
    }

    public List<GradeItem> GetAll()
    {
        return gradeRepository.GetAll();
    }

    public GradeItem? GetById(int id)
    {
        return gradeRepository.GetById(id);
    }

    public double GetCurrentAverage(int courseId)
    {
        return CalculateCurrentAverage(gradeRepository.GetByCourse(courseId));
    }

    /// <summary>
    /// Distinguishes an ungraded course from a course whose entered grades average zero.
    /// </summary>
    public double? GetCurrentAverageOrNull(int courseId)
    {
        List<GradeItem> gradeItems = gradeRepository.GetByCourse(courseId);
        return gradeItems.Count == 0 ? null : CalculateCurrentAverage(gradeItems);
    }

    public double GetNeededOnFinal(int courseId, double finalWeightPercent, double targetPercent)
    {
        if (!double.IsFinite(finalWeightPercent) || finalWeightPercent <= 0 || finalWeightPercent > 100)
        {
            throw new ValidationException("Final exam weight must be greater than 0 and at most 100 percent.");
        }

        if (!double.IsFinite(targetPercent) || targetPercent < 0 || targetPercent > 100)
        {
            throw new ValidationException("Target percentage must be between 0 and 100.");
        }

        if (courseRepository.GetById(courseId) is null)
        {
            throw new ValidationException("The selected course does not exist.");
        }

        List<GradeItem> gradeItems = gradeRepository.GetByCourse(courseId);
        if (finalWeightPercent < 100 && gradeItems.Sum(item => item.WeightPercent) <= 0)
        {
            throw new ValidationException("Enter at least one grade with a positive weight before estimating the final score.");
        }

        // Assume entered grades represent the entire non-final portion of the course.
        double currentAverage = CalculateCurrentAverage(gradeItems);
        double finalWeight = finalWeightPercent / 100.0;
        double needed = (targetPercent - currentAverage * (1 - finalWeight)) / finalWeight;

        // Zero means the target is already secured. Above 100 means it cannot be reached.
        return Math.Max(0, needed);
    }

    public double GetOverallGpa()
    {
        double weightedPoints = 0;
        double totalCredits = 0;

        foreach (Course course in courseRepository.GetAll())
        {
            List<GradeItem> gradeItems = gradeRepository.GetByCourse(course.Id);
            if (course.Credits <= 0 || gradeItems.Sum(item => item.WeightPercent) <= 0)
            {
                continue;
            }

            double average = CalculateCurrentAverage(gradeItems);
            double points = GetGradePoints(average);
            weightedPoints += points * course.Credits;
            totalCredits += course.Credits;
        }

        return totalCredits > 0 ? weightedPoints / totalCredits : 0;
    }

    private void Validate(GradeItem gradeItem)
    {
        if (gradeItem is null)
        {
            throw new ValidationException("A grade item is required.");
        }

        if (!double.IsFinite(gradeItem.MaxScore) || gradeItem.MaxScore <= 0)
        {
            throw new ValidationException("Maximum score must be greater than 0.");
        }

        if (!double.IsFinite(gradeItem.ScoreObtained) || gradeItem.ScoreObtained < 0 || gradeItem.ScoreObtained > gradeItem.MaxScore)
        {
            throw new ValidationException("Score must be between 0 and the maximum score.");
        }

        if (!double.IsFinite(gradeItem.WeightPercent) || gradeItem.WeightPercent < 0 || gradeItem.WeightPercent > 100)
        {
            throw new ValidationException("Grade weight must be between 0 and 100 percent.");
        }

        if (courseRepository.GetById(gradeItem.CourseId) is null)
        {
            throw new ValidationException("The selected course does not exist.");
        }
    }

    private static double CalculateCurrentAverage(List<GradeItem> gradeItems)
    {
        double totalWeight = gradeItems.Sum(item => item.WeightPercent);
        if (totalWeight <= 0)
        {
            return 0;
        }

        double weightedPercentages = gradeItems.Sum(item =>
            (item.ScoreObtained / item.MaxScore * 100.0) * item.WeightPercent);

        return weightedPercentages / totalWeight;
    }

    private static double GetGradePoints(double percentage)
    {
        // A simple estimate for this project, rather than an institution-specific grade policy.
        if (percentage >= 90) return 4.0;
        if (percentage >= 80) return 3.0;
        if (percentage >= 70) return 2.0;
        if (percentage >= 60) return 1.0;
        return 0;
    }
}
