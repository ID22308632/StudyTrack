using StudyTrack.Helpers;
using StudyTrack.Models;
using StudyTrack.Services;
using StudyTrack.Tests.Fakes;

namespace StudyTrack.Tests;

public class GradeServiceTests
{
    private const int Precision = 10;
    private readonly FakeCourseRepository courses = new();
    private readonly FakeGradeRepository grades = new();
    private readonly GradeService service;

    // xUnit creates a fresh instance, including both repositories, for each case.
    public GradeServiceTests()
    {
        service = new GradeService(grades, courses);
    }

    private int AddCourse(int credits = 3)
    {
        return courses.Add(new Course { Name = "Mathematics", Credits = credits });
    }

    private static GradeItem Grade(int courseId, double score, double max = 100, double weight = 20)
    {
        return new GradeItem
        {
            CourseId = courseId,
            Name = "Quiz",
            ScoreObtained = score,
            MaxScore = max,
            WeightPercent = weight
        };
    }

    // Percentages

    [Theory]
    [InlineData(0, 20, 0)]
    [InlineData(17, 17, 100)]
    [InlineData(18, 24, 75)]
    [InlineData(7.5, 12.5, 60)]
    [InlineData(1, 3, 33.33333333333333)]
    public void GetPercentage_ConvertsPointsToPercent(double score, double max, double expected)
    {
        var grade = Grade(AddCourse(), score, max);

        double percentage = service.GetPercentage(grade);

        Assert.Equal(expected, percentage, Precision);
    }

    // Current behaviour for unvalidated input. Add and Update reject these maxima.
    [Theory]
    [InlineData(0, 0, double.NaN)]
    [InlineData(5, 0, double.PositiveInfinity)]
    [InlineData(5, -10, -50)]
    public void GetPercentage_UsesRawDivisionForInvalidMaxima(double score, double max, double expected)
    {
        var grade = Grade(AddCourse(), score, max);

        double percentage = service.GetPercentage(grade);

        Assert.Equal(expected, percentage);
    }

    // Validation

    [Theory]
    [InlineData(0, 10, 0)]
    [InlineData(10, 10, 100)]
    [InlineData(8.25, 10.5, 12.75)]
    public void Validation_AcceptsBoundariesAndFractionalValues(double score, double max, double weight)
    {
        var grade = Grade(AddCourse(), score, max, weight);

        var errors = service.GetValidationErrors(grade);

        Assert.Empty(errors);
        int id = service.Add(grade);
        Assert.NotNull(grades.GetById(id));
    }

    [Fact]
    public void Validation_MissingItemReturnsAnItemErrorAndCannotBeSaved()
    {
        var errors = service.GetValidationErrors(null!);

        Assert.Contains(nameof(GradeItem), errors.Keys);
        Assert.Throws<ValidationException>(() => service.Add(null!));
        Assert.Throws<ValidationException>(() => service.Update(null!));
        Assert.Empty(grades.GetAll());
    }

    [Theory]
    [InlineData("")]
    [InlineData("  \t ")]
    public void Validation_RejectsBlankNames(string name)
    {
        var grade = Grade(AddCourse(), 80);
        grade.Name = name;

        AssertRejected(grade, nameof(GradeItem.Name));
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(10.01)]
    [InlineData(double.NaN)]
    [InlineData(double.PositiveInfinity)]
    [InlineData(double.NegativeInfinity)]
    public void Validation_RejectsInvalidScores(double score)
    {
        var grade = Grade(AddCourse(), score, max: 10);

        AssertRejected(grade, nameof(GradeItem.ScoreObtained));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    [InlineData(double.NaN)]
    [InlineData(double.PositiveInfinity)]
    [InlineData(double.NegativeInfinity)]
    public void Validation_RejectsInvalidMaxima(double max)
    {
        var grade = Grade(AddCourse(), 0, max);

        AssertRejected(grade, nameof(GradeItem.MaxScore));
    }

    [Theory]
    [InlineData(-0.1)]
    [InlineData(100.1)]
    [InlineData(double.NaN)]
    [InlineData(double.PositiveInfinity)]
    [InlineData(double.NegativeInfinity)]
    public void Validation_RejectsInvalidWeights(double weight)
    {
        var grade = Grade(AddCourse(), 80, weight: weight);

        AssertRejected(grade, nameof(GradeItem.WeightPercent));
    }

    private void AssertRejected(GradeItem invalid, string field)
    {
        int id = grades.Add(Grade(invalid.CourseId, 72));

        var errors = service.GetValidationErrors(invalid);

        Assert.Contains(field, errors.Keys);
        Assert.False(string.IsNullOrWhiteSpace(errors[field]));
        Assert.Throws<ValidationException>(() => service.Add(invalid));
        invalid.Id = id;
        Assert.Throws<ValidationException>(() => service.Update(invalid));
        var stored = Assert.Single(grades.GetAll());
        Assert.Equal(id, stored.Id);
        Assert.Equal(72, stored.ScoreObtained);
    }

    [Fact]
    public void Validation_ReportsMultipleInvalidFieldsTogether()
    {
        var grade = Grade(AddCourse(), -1, max: 0, weight: 101);
        grade.Name = "";

        var errors = service.GetValidationErrors(grade);

        Assert.Contains(nameof(GradeItem.Name), errors.Keys);
        Assert.Contains(nameof(GradeItem.ScoreObtained), errors.Keys);
        Assert.Contains(nameof(GradeItem.MaxScore), errors.Keys);
        Assert.Contains(nameof(GradeItem.WeightPercent), errors.Keys);
    }

    [Fact]
    public void Validation_MissingCourseIsCheckedWhenSavingEvenIfFieldsAreValid()
    {
        int courseId = AddCourse();
        int id = grades.Add(Grade(courseId, 72));
        var grade = Grade(courseId: 999, score: 90);

        Assert.Empty(service.GetValidationErrors(grade));
        Assert.Throws<ValidationException>(() => service.Add(grade));
        grade.Id = id;
        Assert.Throws<ValidationException>(() => service.Update(grade));

        var stored = Assert.Single(grades.GetAll());
        Assert.Equal(courseId, stored.CourseId);
        Assert.Equal(72, stored.ScoreObtained);
    }

    // Weighted averages

    [Fact]
    public void Average_OnlyTheNullableMethodReturnsNullForAnUngradedCourse()
    {
        int courseId = AddCourse();

        Assert.Equal(0, service.GetCurrentAverage(courseId));
        Assert.Null(service.GetCurrentAverageOrNull(courseId));
    }

    [Theory]
    [InlineData(0, 20, 0)]
    [InlineData(9, 0, 0)]
    [InlineData(7.5, 12.5, 75)]
    public void Average_AnEnteredGradeAlwaysHasANumericAverage(double score, double weight, double expected)
    {
        int courseId = AddCourse();
        grades.Add(Grade(courseId, score, max: 10, weight: weight));

        AssertAverage(courseId, expected);
    }

    [Theory]
    [InlineData(8, 10, 20, 45, 50, 30, 86)] // 80% and 90%, weighted 20 and 30
    [InlineData(6, 10, 20, 45, 50, 20, 75)]
    [InlineData(3, 4, 12.5, 5, 5, 37.5, 93.75)]
    [InlineData(4, 5, 20, 0, 50, 0, 80)]
    [InlineData(4, 5, 0, 45, 50, 0, 0)]
    public void Average_WeightsEachPercentageByItsShareOfEnteredWeight(
        double scoreA, double maxA, double weightA, double scoreB, double maxB, double weightB, double expected)
    {
        int courseId = AddCourse();
        grades.Add(Grade(courseId, scoreA, maxA, weightA));
        grades.Add(Grade(courseId, scoreB, maxB, weightB));

        AssertAverage(courseId, expected);
    }

    private void AssertAverage(int courseId, double expected)
    {
        double average = service.GetCurrentAverage(courseId);
        double? nullableAverage = service.GetCurrentAverageOrNull(courseId);

        Assert.Equal(expected, average, Precision);
        Assert.NotNull(nullableAverage);
        Assert.Equal(expected, nullableAverage.Value, Precision);
    }

    [Fact]
    public void Average_UsesOnlyTheSelectedCourse()
    {
        int first = AddCourse();
        int second = AddCourse();
        grades.Add(Grade(first, 90));
        grades.Add(Grade(second, 45));

        AssertAverage(first, 90);
        AssertAverage(second, 45);
    }

    [Fact]
    public void WeightedAverageOrNull_IsNullWithoutAnyGrades()
    {
        int courseId = AddCourse();

        Assert.Null(service.GetWeightedAverageOrNull(courseId));
    }

    [Fact]
    public void WeightedAverageOrNull_IsNullWhenEveryGradeHasZeroWeight()
    {
        int courseId = AddCourse();
        grades.Add(Grade(courseId, 90, weight: 0));
        grades.Add(Grade(courseId, 40, weight: 0));

        Assert.Null(service.GetWeightedAverageOrNull(courseId));
        // The stored calculation is unchanged: it still reports 0 here.
        Assert.Equal(0, service.GetCurrentAverage(courseId), Precision);
    }

    [Fact]
    public void WeightedAverageOrNull_MatchesTheNormalAverageWhenWeighted()
    {
        int courseId = AddCourse();
        grades.Add(Grade(courseId, 80, weight: 20));
        grades.Add(Grade(courseId, 90, weight: 30));

        double? average = service.GetWeightedAverageOrNull(courseId);

        Assert.NotNull(average);
        Assert.Equal(86, average.Value, Precision);
        Assert.Equal(service.GetCurrentAverage(courseId), average.Value, Precision);
    }

    // Total weight

    [Theory]
    [InlineData(new double[] { }, 0)]
    [InlineData(new double[] { 12.5 }, 12.5)]
    [InlineData(new double[] { 0, 0 }, 0)]
    [InlineData(new double[] { 20, 0, 30.25 }, 50.25)]
    [InlineData(new double[] { 40, 60 }, 100)]
    public void GetTotalWeight_SumsTheEnteredWeights(double[] weights, double expected)
    {
        int courseId = AddCourse();
        var items = weights.Select(weight => Grade(courseId, 80, weight: weight));

        double total = service.GetTotalWeight(items);

        Assert.Equal(expected, total, Precision);
    }

    [Fact]
    public void GetTotalWeight_CurrentlyAllowsIndividuallyValidWeightsToExceedOneHundredInTotal()
    {
        int courseId = AddCourse();

        // Documents today's per-item validation. A combined limit is a separate policy decision.
        service.Add(Grade(courseId, 80, weight: 60));
        service.Add(Grade(courseId, 90, weight: 70));

        Assert.Equal(130, service.GetTotalWeight(grades.GetByCourse(courseId)));
    }

    // Final exam estimates

    [Fact]
    public void GetNeededOnFinal_ReturnsExactlyOneHundredWhenAPerfectScoreMeetsTheTarget()
    {
        int courseId = AddCourse();
        grades.Add(Grade(courseId, 90, weight: 70));

        double needed = service.GetNeededOnFinal(courseId, finalWeightPercent: 30, targetPercent: 93);

        // Even a tiny excess would make the calculator report an unreachable target.
        Assert.Equal(100.0, needed);
    }

    [Theory]
    [InlineData(80, 40, 81, 82.5)]
    [InlineData(80, 40, 88, 100)]
    [InlineData(80, 50, 89.99999999975, 99.9999999995)]
    [InlineData(80, 50, 90.000000005, 100.00000001)]
    [InlineData(80, 40, 100, 130)]
    [InlineData(80, 40, 48, 0)]
    [InlineData(80, 40, 45, 0)]
    [InlineData(80, 40, 0, 0)]
    [InlineData(80, 100, 92, 92)]
    public void GetNeededOnFinal_PreservesAchievableAndUnreachableScoresAndFloorsNegativeResultsAtZero(
        double average, double finalWeight, double target, double expected)
    {
        int courseId = AddCourse();
        grades.Add(Grade(courseId, average));

        double needed = service.GetNeededOnFinal(courseId, finalWeight, target);

        Assert.Equal(expected, needed, Precision);
    }

    [Fact]
    public void GetNeededOnFinal_TreatsTheWeightedAverageAsAllNonFinalCoursework()
    {
        int courseId = AddCourse();
        grades.Add(Grade(courseId, 8, max: 10, weight: 20));
        grades.Add(Grade(courseId, 45, max: 50, weight: 30));

        double needed = service.GetNeededOnFinal(courseId, finalWeightPercent: 40, targetPercent: 85);

        // The 86% average contributes 51.6 points. The final must supply the other 33.4.
        Assert.Equal(83.5, needed, Precision);
    }

    [Theory]
    [InlineData(0, 80)]
    [InlineData(-1, 80)]
    [InlineData(101, 80)]
    [InlineData(double.NaN, 80)]
    [InlineData(double.PositiveInfinity, 80)]
    [InlineData(double.NegativeInfinity, 80)]
    [InlineData(40, -1)]
    [InlineData(40, 101)]
    [InlineData(40, double.NaN)]
    [InlineData(40, double.PositiveInfinity)]
    [InlineData(40, double.NegativeInfinity)]
    public void GetNeededOnFinal_RejectsInvalidPercentages(double finalWeight, double target)
    {
        int courseId = AddCourse();
        grades.Add(Grade(courseId, 80));

        Assert.Throws<ValidationException>(() => service.GetNeededOnFinal(courseId, finalWeight, target));
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void GetNeededOnFinal_WithoutPositiveWeightOnlyAFullWeightFinalIsAllowed(bool hasZeroWeightGrade)
    {
        int courseId = AddCourse();
        if (hasZeroWeightGrade) grades.Add(Grade(courseId, 90, weight: 0));

        Assert.Throws<ValidationException>(() => service.GetNeededOnFinal(courseId, 40, 75));
        Assert.Equal(75, service.GetNeededOnFinal(courseId, 100, 75));
    }

    [Fact]
    public void GetNeededOnFinal_EvenAFullWeightFinalRequiresAnExistingCourse()
    {
        Assert.Throws<ValidationException>(() => service.GetNeededOnFinal(999, 100, 75));
    }

    // Estimated GPA using StudyTrack's own grade bands.

    [Theory]
    [InlineData(59.99, 0)]
    [InlineData(60, 1)]
    [InlineData(69.99, 1)]
    [InlineData(70, 2)]
    [InlineData(79.99, 2)]
    [InlineData(80, 3)]
    [InlineData(89.99, 3)]
    [InlineData(90, 4)]
    [InlineData(100, 4)]
    public void GetOverallGpa_UsesTheEstimatedGradeBands(double percentage, double expected)
    {
        grades.Add(Grade(AddCourse(), percentage));

        double gpa = service.GetOverallGpa();

        Assert.Equal(expected, gpa, Precision);
    }

    [Fact]
    public void GetOverallGpa_ConvertsEachCourseAverageToPointsBeforeCombiningEqualCredits()
    {
        int first = AddCourse(credits: 3);
        int second = AddCourse(credits: 3);
        grades.Add(Grade(first, 70, weight: 10));
        grades.Add(Grade(first, 100, weight: 30));
        grades.Add(Grade(second, 30));

        double gpa = service.GetOverallGpa();

        // 92.5% gives 4 points. The failing course gives 0 but still counts toward credits.
        Assert.Equal(2, gpa, Precision);
    }

    [Fact]
    public void GetOverallGpa_WeightsCoursePointsByCredits()
    {
        grades.Add(Grade(AddCourse(credits: 3), 95));
        grades.Add(Grade(AddCourse(credits: 1), 75));

        double gpa = service.GetOverallGpa();

        // (3 credits x 4 points + 1 credit x 2 points) / 4 credits = 3.5.
        Assert.Equal(3.5, gpa, Precision);
    }

    [Fact]
    public void GetOverallGpa_ExcludesUncreditedUngradedAndZeroWeightCourses()
    {
        grades.Add(Grade(AddCourse(credits: 3), 85));
        grades.Add(Grade(AddCourse(credits: 0), 95));
        AddCourse(credits: 4);
        grades.Add(Grade(AddCourse(credits: 2), 95, weight: 0));

        double gpa = service.GetOverallGpa();

        Assert.Equal(3, gpa, Precision);
    }

    [Fact]
    public void GetOverallGpa_ReturnsZeroWhenNoCoursesQualify()
    {
        AddCourse();
        grades.Add(Grade(AddCourse(credits: 0), 95));
        grades.Add(Grade(AddCourse(), 90, weight: 0));

        Assert.Equal(0, service.GetOverallGpa());
    }

    [Fact]
    public void GetOverallGpa_ReturnsZeroForAnEmptyRepository()
    {
        Assert.Equal(0, service.GetOverallGpa());
    }

    // Repository interactions

    [Fact]
    public void Add_StoresTheGradeAndReturnsItsGeneratedId()
    {
        int courseId = AddCourse();
        grades.Add(Grade(courseId, 65));
        var grade = Grade(courseId, 8.5, max: 10, weight: 12.5);

        int id = service.Add(grade);

        var stored = grades.GetById(id);
        Assert.NotNull(stored);
        Assert.Equal(courseId, stored.CourseId);
        Assert.Equal("Quiz", stored.Name);
        Assert.Equal(8.5, stored.ScoreObtained);
        Assert.Equal(10, stored.MaxScore);
        Assert.Equal(12.5, stored.WeightPercent);
    }

    [Fact]
    public void Update_ReplacesOnlyTheSelectedGrade()
    {
        int courseId = AddCourse();
        int otherId = grades.Add(Grade(courseId, 70));
        int id = grades.Add(Grade(courseId, 80));
        var edited = Grade(courseId, 18, max: 20, weight: 30);
        edited.Id = id;
        edited.Name = "Midterm";

        service.Update(edited);

        var stored = grades.GetById(id);
        Assert.NotNull(stored);
        Assert.Equal("Midterm", stored.Name);
        Assert.Equal(18, stored.ScoreObtained);
        Assert.Equal(20, stored.MaxScore);
        Assert.Equal(30, stored.WeightPercent);
        Assert.Equal(70, grades.GetById(otherId)!.ScoreObtained);
        Assert.Equal(2, grades.GetAll().Count);
    }

    [Fact]
    public void Delete_RemovesOnlyTheRequestedId()
    {
        int courseId = AddCourse();
        int keep = grades.Add(Grade(courseId, 70));
        int remove = grades.Add(Grade(courseId, 80));

        service.Delete(remove);

        Assert.Null(grades.GetById(remove));
        Assert.Equal(keep, Assert.Single(grades.GetAll()).Id);
    }

    [Fact]
    public void GetByCourse_ReturnsAllAndOnlyTheRequestedCoursesGrades()
    {
        int first = AddCourse();
        int second = AddCourse();
        int quiz = grades.Add(Grade(second, 85));
        grades.Add(Grade(first, 70));
        int exam = grades.Add(Grade(second, 90));

        var result = service.GetByCourse(second);

        Assert.Equal(new[] { quiz, exam }, result.Select(item => item.Id).OrderBy(id => id));
        Assert.All(result, item => Assert.Equal(second, item.CourseId));
    }
}
