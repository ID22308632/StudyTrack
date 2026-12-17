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

    public List<GradeItem> GetByCourse(int courseId)
    {
        return gradeRepository.GetByCourse(courseId);
    }

    public double GetPercentage(GradeItem gradeItem)
    {
        return gradeItem.ScoreObtained / gradeItem.MaxScore * 100.0;
    }

    public double GetTotalWeight(IEnumerable<GradeItem> gradeItems)
    {
        return gradeItems.Sum(item => item.WeightPercent);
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

    /// <summary>
    /// The weighted average, or null when no grade has a positive weight yet.
    /// Lets pages show "—" instead of a misleading 0%. The calculation itself is unchanged.
    /// </summary>
    public double? GetWeightedAverageOrNull(int courseId)
    {
        List<GradeItem> gradeItems = gradeRepository.GetByCourse(courseId);
        return GetTotalWeight(gradeItems) > 0 ? CalculateCurrentAverage(gradeItems) : null;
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
        if (finalWeightPercent < 100 && GetTotalWeight(gradeItems) <= 0)
        {
            throw new ValidationException("Enter at least one grade with a positive weight before estimating the final score.");
        }

        // Assume entered grades represent the entire non-final portion of the course.
        double currentAverage = CalculateCurrentAverage(gradeItems);
        double finalWeight = finalWeightPercent / 100.0;
        double needed = (targetPercent - currentAverage * (1 - finalWeight)) / finalWeight;

        // Rounding can push a perfect score just over 100. Allow only a billionth of a percentage point.
        const double roundingTolerance = 1e-9;
        if (needed > 100 && needed <= 100 + roundingTolerance)
        {
            return 100;
        }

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
            if (course.Credits <= 0 || GetTotalWeight(gradeItems) <= 0)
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

    /// <summary>
    /// Share the same field errors between the editor and both save operations.
    /// </summary>
    public Dictionary<string, string> GetValidationErrors(GradeItem gradeItem)
    {
        Dictionary<string, string> errors = new Dictionary<string, string>();
        if (gradeItem is null)
        {
            errors[nameof(GradeItem)] = "A grade item is required.";
            return errors;
        }

        if (string.IsNullOrWhiteSpace(gradeItem.Name))
        {
            errors[nameof(GradeItem.Name)] = "Enter a name for this grade.";
        }

        if (!double.IsFinite(gradeItem.MaxScore) || gradeItem.MaxScore <= 0)
        {
            errors[nameof(GradeItem.MaxScore)] = "Maximum score must be greater than 0.";
        }

        if (!double.IsFinite(gradeItem.ScoreObtained) || gradeItem.ScoreObtained < 0 || gradeItem.ScoreObtained > gradeItem.MaxScore)
        {
            errors[nameof(GradeItem.ScoreObtained)] = "Score must be between 0 and the maximum score.";
        }

        if (!double.IsFinite(gradeItem.WeightPercent) || gradeItem.WeightPercent < 0 || gradeItem.WeightPercent > 100)
        {
            errors[nameof(GradeItem.WeightPercent)] = "Grade weight must be between 0 and 100 percent.";
        }

        return errors;
    }

    private void Validate(GradeItem gradeItem)
    {
        Dictionary<string, string> errors = GetValidationErrors(gradeItem);
        if (errors.Count > 0)
        {
            throw new ValidationException(errors.Values.First());
        }

        if (courseRepository.GetById(gradeItem.CourseId) is null)
        {
            throw new ValidationException("The selected course does not exist.");
        }
    }

    private double CalculateCurrentAverage(List<GradeItem> gradeItems)
    {
        double totalWeight = GetTotalWeight(gradeItems);
        if (totalWeight <= 0)
        {
            return 0;
        }

        double weightedPercentages = gradeItems.Sum(item => GetPercentage(item) * item.WeightPercent);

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
