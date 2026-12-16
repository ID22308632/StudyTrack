using StudyTrack.Data;
using StudyTrack.Models;

namespace StudyTrack.Tests.Fakes;

internal class FakeGradeRepository : IGradeRepository
{
    private readonly List<GradeItem> grades = new();
    private int nextId = 1;

    public int Add(GradeItem gradeItem)
    {
        GradeItem stored = Copy(gradeItem);
        stored.Id = nextId++;
        grades.Add(stored);
        return stored.Id;
    }

    public void Update(GradeItem gradeItem)
    {
        int index = grades.FindIndex(item => item.Id == gradeItem.Id);
        if (index >= 0) grades[index] = Copy(gradeItem);
    }

    public void Delete(int id) => grades.RemoveAll(grade => grade.Id == id);

    public GradeItem? GetById(int id)
    {
        GradeItem? grade = grades.Find(item => item.Id == id);
        return grade == null ? null : Copy(grade);
    }

    public List<GradeItem> GetAll() => grades.Select(Copy).ToList();

    public List<GradeItem> GetByCourse(int courseId)
    {
        return grades.Where(grade => grade.CourseId == courseId).Select(Copy).ToList();
    }

    // Editing a retrieved grade should only change stored data after Update.
    private static GradeItem Copy(GradeItem grade) => new GradeItem
    {
        Id = grade.Id,
        CourseId = grade.CourseId,
        Name = grade.Name,
        ScoreObtained = grade.ScoreObtained,
        MaxScore = grade.MaxScore,
        WeightPercent = grade.WeightPercent
    };
}
