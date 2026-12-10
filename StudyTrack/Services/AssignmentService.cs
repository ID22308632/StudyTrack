using StudyTrack.Data;
using StudyTrack.Helpers;
using StudyTrack.Models;

namespace StudyTrack.Services;

/// <summary>
/// Applies assignment rules and delegates storage to the repositories.
/// </summary>
public class AssignmentService : IAssignmentService
{
    private readonly IAssignmentRepository assignmentRepository;
    private readonly ICourseRepository courseRepository;
    private readonly ISubTaskRepository subTaskRepository;

    public AssignmentService(
        IAssignmentRepository assignmentRepository,
        ICourseRepository courseRepository,
        ISubTaskRepository subTaskRepository)
    {
        ArgumentNullException.ThrowIfNull(assignmentRepository);
        ArgumentNullException.ThrowIfNull(courseRepository);
        ArgumentNullException.ThrowIfNull(subTaskRepository);

        this.assignmentRepository = assignmentRepository;
        this.courseRepository = courseRepository;
        this.subTaskRepository = subTaskRepository;
    }

    public int Add(Assignment assignment)
    {
        Validate(assignment, isNew: true);
        return assignmentRepository.Add(assignment);
    }

    public void Update(Assignment assignment)
    {
        Validate(assignment, isNew: false);
        assignmentRepository.Update(assignment);
    }

    public void Delete(int id)
    {
        assignmentRepository.Delete(id);
    }

    public List<Assignment> GetAll()
    {
        return assignmentRepository.GetAll();
    }

    public Assignment? GetById(int id)
    {
        return assignmentRepository.GetById(id);
    }

    public List<Assignment> Search(string text)
    {
        return assignmentRepository.Search(text);
    }

    public List<Assignment> GetByCourse(int courseId)
    {
        return assignmentRepository.GetByCourse(courseId);
    }

    public List<Assignment> GetByStatus(Status status)
    {
        return assignmentRepository.GetByStatus(status);
    }

    public List<Assignment> GetDueBetween(DateTime startDate, DateTime endDate)
    {
        return assignmentRepository.GetDueBetween(startDate, endDate);
    }

    public string GetUrgencyLabel(Assignment assignment)
    {
        if (assignment is null)
        {
            throw new ValidationException("An assignment is required.");
        }

        if (assignment.Status == Status.Completed)
        {
            return "Completed";
        }

        // Urgency uses calendar dates, so today's tasks remain "Due Today" all day.
        DateTime today = DateTime.Today;
        DateTime dueDate = assignment.DueDate.Date;
        if (dueDate < today)
        {
            return "Overdue";
        }

        if (dueDate == today)
        {
            return "Due Today";
        }

        if (dueDate <= today.AddDays(3))
        {
            return "Due Soon";
        }

        return "Upcoming";
    }

    public int GetPriorityScore(Assignment assignment)
    {
        if (assignment is null)
        {
            throw new ValidationException("An assignment is required.");
        }

        int priorityPoints = assignment.Priority switch
        {
            Priority.High => 3,
            Priority.Medium => 2,
            _ => 1
        };

        int daysLeft = (assignment.DueDate.Date - DateTime.Today).Days;

        // Higher priority adds points; fewer days left increases urgency.
        // Example: High priority due in two days = 3 * 10 - 2 = 28.
        return priorityPoints * 10 - daysLeft;
    }

    public List<Assignment> GetSortedByUrgency()
    {
        return assignmentRepository.GetAll()
            .Where(assignment => assignment.Status != Status.Completed)
            .OrderByDescending(GetPriorityScore)
            .ThenBy(assignment => assignment.DueDate)
            .ThenBy(assignment => assignment.Id)
            .ToList();
    }

    public void MarkCompleted(int assignmentId)
    {
        Assignment? assignment = assignmentRepository.GetById(assignmentId);
        if (assignment is null)
        {
            throw new ValidationException("The assignment was not found.");
        }

        assignment.Status = Status.Completed;
        assignment.CompletedDate = DateTime.Now;
        Update(assignment);
    }

    public double GetSubTaskProgress(int assignmentId)
    {
        List<SubTask> subTasks = subTaskRepository.GetByAssignment(assignmentId);
        if (subTasks.Count == 0)
        {
            return 0;
        }

        int completedCount = subTasks.Count(subTask => subTask.IsDone);
        return completedCount * 100.0 / subTasks.Count;
    }

    public int AddSubTask(SubTask subTask)
    {
        if (subTask is null)
        {
            throw new ValidationException("A subtask is required.");
        }

        if (string.IsNullOrWhiteSpace(subTask.Title))
        {
            throw new ValidationException("The subtask title cannot be empty.");
        }

        if (assignmentRepository.GetById(subTask.AssignmentId) is null)
        {
            throw new ValidationException("Choose an existing assignment for the subtask.");
        }

        return subTaskRepository.Add(subTask);
    }

    public void ToggleSubTask(int subTaskId)
    {
        SubTask? subTask = subTaskRepository.GetById(subTaskId);
        if (subTask is null)
        {
            throw new ValidationException("The subtask was not found.");
        }

        subTask.IsDone = !subTask.IsDone;
        subTaskRepository.Update(subTask);
    }

    public void DeleteSubTask(int subTaskId)
    {
        subTaskRepository.Delete(subTaskId);
    }

    private void Validate(Assignment assignment, bool isNew)
    {
        if (assignment is null)
        {
            throw new ValidationException("An assignment is required.");
        }

        if (string.IsNullOrWhiteSpace(assignment.Title))
        {
            throw new ValidationException("The assignment title cannot be empty.");
        }

        if (!double.IsFinite(assignment.EstimatedHours) || assignment.EstimatedHours < 0)
        {
            throw new ValidationException("Estimated hours must be a finite number greater than or equal to zero.");
        }

        // Only new assignments have this restriction; older records can still be updated.
        if (isNew && assignment.DueDate.Date < DateTime.Today.AddDays(-30))
        {
            throw new ValidationException("A new assignment's due date cannot be more than 30 days in the past.");
        }

        if (courseRepository.GetById(assignment.CourseId) is null)
        {
            throw new ValidationException("Choose an existing course for the assignment.");
        }
    }
}
