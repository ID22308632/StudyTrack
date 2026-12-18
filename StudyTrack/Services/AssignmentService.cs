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

    /// <summary>
    /// Supplies the defaults used by the Add Assignment dialog.
    /// </summary>
    public Assignment CreateNewAssignment()
    {
        return new Assignment
        {
            DueDate = DateTime.Today.AddDays(1).AddHours(23).AddMinutes(59),
            Priority = Priority.Medium,
            Category = Category.Homework,
            Status = Status.Open
        };
    }

    public int Add(Assignment assignment, bool isImport = false)
    {
        // Historical imports use the same validation as edits, including all rules except the date limit.
        Validate(assignment, isNew: !isImport);
        SetCompletionDate(assignment);
        return assignmentRepository.Add(assignment);
    }

    /// <summary>
    /// Saves a new assignment and the subtasks collected by its dialog.
    /// </summary>
    public int AddWithSubTasks(Assignment assignment, List<SubTask> subTasks)
    {
        // Check every input before creating the parent record.
        Validate(assignment, isNew: true);
        if (subTasks is null)
        {
            throw new ValidationException("A subtask list is required.");
        }

        foreach (SubTask subTask in subTasks)
        {
            if (subTask is null)
            {
                throw new ValidationException("A subtask is required.");
            }

            ValidateSubTaskTitle(subTask.Title);
        }

        int assignmentId = Add(assignment);
        try
        {
            foreach (SubTask subTask in subTasks)
            {
                // Leave the dialog's pending objects unchanged in case the user must retry.
                AddSubTask(new SubTask
                {
                    AssignmentId = assignmentId,
                    Title = subTask.Title,
                    IsDone = subTask.IsDone
                });
            }

            return assignmentId;
        }
        catch (Exception saveException)
        {
            try
            {
                // The repository's cascade also removes any children already saved.
                assignmentRepository.Delete(assignmentId);
            }
            catch (Exception cleanupException)
            {
                throw new InvalidOperationException(
                    "The assignment was saved, but some subtasks could not be saved. "
                    + "Cleanup also failed. Close this dialog and edit the saved assignment before trying again.",
                    new AggregateException(saveException, cleanupException));
            }

            throw new InvalidOperationException(
                "The assignment and its subtasks could not be saved. No new assignment was kept. Please try again.",
                saveException);
        }
    }

    public void Update(Assignment assignment)
    {
        Validate(assignment, isNew: false);
        SetCompletionDate(assignment);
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

    public int GetDaysUntilDue(Assignment assignment, DateTime today)
    {
        if (assignment is null)
        {
            throw new ValidationException("An assignment is required.");
        }

        // Calendar days, like the urgency labels: 0 means due today (even if the time
        // has passed), 1 means tomorrow and negative numbers mean overdue.
        return (assignment.DueDate.Date - today.Date).Days;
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

    public List<SubTask> GetSubTasks(int assignmentId)
    {
        return subTaskRepository.GetByAssignment(assignmentId);
    }

    public void ValidateSubTaskTitle(string title)
    {
        if (string.IsNullOrWhiteSpace(title))
        {
            throw new ValidationException("The subtask title cannot be empty.");
        }
    }

    public int AddSubTask(SubTask subTask)
    {
        if (subTask is null)
        {
            throw new ValidationException("A subtask is required.");
        }

        ValidateSubTaskTitle(subTask.Title);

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

    internal static bool IsSupportedEstimate(double hours)
    {
        return double.IsFinite(hours) && hours >= 0 && hours <= Assignment.MaxEstimatedHours;
    }

    /// <summary>
    /// Returns every field error so the dialog can place messages next to the correct inputs.
    /// </summary>
    public Dictionary<string, string> GetValidationErrors(Assignment assignment, bool isNew)
    {
        Dictionary<string, string> errors = new Dictionary<string, string>();
        if (assignment is null)
        {
            errors[nameof(Assignment)] = "An assignment is required.";
            return errors;
        }

        if (string.IsNullOrWhiteSpace(assignment.Title))
        {
            errors[nameof(Assignment.Title)] = "The assignment title cannot be empty.";
        }

        if (!IsSupportedEstimate(assignment.EstimatedHours))
        {
            errors[nameof(Assignment.EstimatedHours)] =
                $"Estimated hours must be a number between 0 and {Assignment.MaxEstimatedHours:N0}, inclusive.";
        }

        // Only new assignments have this restriction; older records can still be updated.
        if (isNew && assignment.DueDate.Date < DateTime.Today.AddDays(-30))
        {
            errors[nameof(Assignment.DueDate)] = "A new assignment's due date cannot be more than 30 days in the past.";
        }

        if (courseRepository.GetById(assignment.CourseId) is null)
        {
            errors[nameof(Assignment.CourseId)] = "Choose an existing course for the assignment.";
        }

        return errors;
    }

    private void Validate(Assignment assignment, bool isNew)
    {
        Dictionary<string, string> errors = GetValidationErrors(assignment, isNew);
        if (errors.Count > 0)
        {
            throw new ValidationException(string.Join(Environment.NewLine, errors.Values));
        }
    }

    private static void SetCompletionDate(Assignment assignment)
    {
        if (assignment.Status == Status.Completed)
        {
            if (!assignment.CompletedDate.HasValue)
            {
                assignment.CompletedDate = DateTime.Now;
            }
        }
        else
        {
            assignment.CompletedDate = null;
        }
    }
}
