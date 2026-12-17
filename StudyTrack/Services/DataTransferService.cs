using System.Diagnostics;
using System.Globalization;
using System.Text;
using StudyTrack.Helpers;
using StudyTrack.Models;

namespace StudyTrack.Services;

/// <summary>
/// Transfers assignment data by course name so files work across different databases.
/// </summary>
public class DataTransferService : IDataTransferService
{
    private const string DateFormat = "yyyy-MM-dd HH:mm";
    private const string PreciseDateFormat = DateFormat + ":ss.FFFFFFF";
    private static readonly string[] Headers =
    {
        "Title", "Course", "DueDate", "Priority", "Category", "Status", "EstimatedHours", "Description"
    };

    private readonly IAssignmentService assignmentService;
    private readonly ICourseService courseService;

    public DataTransferService(IAssignmentService assignmentService, ICourseService courseService)
    {
        this.assignmentService = assignmentService ?? throw new ArgumentNullException(nameof(assignmentService));
        this.courseService = courseService ?? throw new ArgumentNullException(nameof(courseService));
    }

    public void ExportAssignmentsToCsv(string filePath)
    {
        var courses = courseService.GetAll().ToDictionary(course => course.Id, course => course.Name);
        List<Assignment> assignments = assignmentService.GetAll();

        // Include the UTF-8 byte order mark so Excel recognizes non-English text.
        using StreamWriter writer = new StreamWriter(filePath, false, new UTF8Encoding(true));
        writer.NewLine = "\r\n";
        writer.WriteLine(string.Join(",", Headers));
        foreach (Assignment assignment in assignments)
        {
            string[] fields =
            {
                assignment.Title,
                courses[assignment.CourseId],
                FormatDueDate(assignment.DueDate),
                assignment.Priority.ToString(),
                assignment.Category.ToString(),
                assignment.Status.ToString(),
                assignment.EstimatedHours.ToString(CultureInfo.InvariantCulture),
                assignment.Description
            };
            writer.WriteLine(string.Join(",", fields.Select(EscapeField)));
        }
    }

    private static string EscapeField(string value)
    {
        if (!value.Contains(',') && !value.Contains('"') && !value.Contains('\r') && !value.Contains('\n'))
            return value;

        return "\"" + value.Replace("\"", "\"\"") + "\"";
    }

    public ImportResult ImportAssignmentsFromCsv(string filePath)
    {
        ImportResult result = new ImportResult();
        try
        {
            using StreamReader reader = new StreamReader(filePath, new UTF8Encoding(false, true));
            List<string>? header = ReadRow(reader, out string? headerError);
            if (header is null)
            {
                result.Messages.Add("The CSV file is empty.");
                return result;
            }

            // Map by heading rather than position, so moving a column is safe.
            var columns = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
            for (int i = 0; i < header.Count; i++)
            {
                string name = header[i].Trim();
                if (!columns.TryAdd(name, i)) headerError = $"Duplicate column '{name}'.";
            }
            string[] missing = Headers.Where(name => !columns.ContainsKey(name)).ToArray();
            if (missing.Length > 0) headerError = "Missing columns: " + string.Join(", ", missing);
            if (headerError != null)
            {
                result.Messages.Add("Row 1: " + headerError);
                while (ReadRow(reader, out _) != null) result.SkippedCount++;
                return result;
            }

            var courses = courseService.GetAll().ToLookup(course => course.Name.Trim(), StringComparer.OrdinalIgnoreCase);

            // Remember every assignment already saved, so importing a file again does not copy it.
            var knownAssignments = assignmentService.GetAll().Select(GetDuplicateKey).ToHashSet();
            int rowNumber = 1;
            while (ReadRow(reader, out string? error) is List<string> fields)
            {
                rowNumber++;
                try
                {
                    if (error != null) throw new ValidationException(error);
                    if (fields.Count != header.Count)
                        throw new ValidationException($"Expected {header.Count} fields, found {fields.Count}.");

                    Assignment assignment = ReadAssignment(fields, columns, courses);
                    var key = GetDuplicateKey(assignment);
                    if (knownAssignments.Contains(key))
                    {
                        // Existing assignments are never changed; the repeated row is just left out.
                        result.DuplicateCount++;
                        continue;
                    }

                    assignmentService.Add(assignment, isImport: true);
                    // Also catches the same row appearing again later in this file.
                    knownAssignments.Add(key);
                    result.ImportedCount++;
                }
                catch (ValidationException exception)
                {
                    result.SkippedCount++;
                    result.Messages.Add($"Row {rowNumber}: {exception.Message}");
                }
                catch (InvalidOperationException exception)
                {
                    Debug.WriteLine(exception);
                    result.SkippedCount++;
                    result.Messages.Add($"Row {rowNumber}: could not save the assignment.");
                }
            }
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException or ArgumentException)
        {
            // Keep the count of any assignments already saved if reading fails partway through.
            Debug.WriteLine(exception);
            result.Messages.Insert(0, "Could not read the CSV. Check the file and save it as UTF-8.");
        }

        return result;
    }

    private static Assignment ReadAssignment(List<string> fields, Dictionary<string, int> columns,
        ILookup<string, Course> courses)
    {
        string courseName = fields[columns["Course"]].Trim();
        var matches = courses[courseName];
        if (!matches.Any()) throw new ValidationException($"course '{courseName}' not found.");
        if (matches.Count() > 1) throw new ValidationException($"More than one course is named '{courseName}'.");

        DateTime dueDate = ReadDueDate(fields[columns["DueDate"]].Trim());

        if (!double.TryParse(fields[columns["EstimatedHours"]], NumberStyles.Float,
            CultureInfo.InvariantCulture, out double hours) || !double.IsFinite(hours) || hours < 0)
            throw new ValidationException("Estimated hours must be a number greater than or equal to zero.");

        return new Assignment
        {
            Title = fields[columns["Title"]],
            CourseId = matches.First().Id,
            DueDate = dueDate,
            Priority = ReadEnum<Priority>(fields[columns["Priority"]]),
            Category = ReadEnum<Category>(fields[columns["Category"]]),
            Status = ReadEnum<Status>(fields[columns["Status"]]),
            EstimatedHours = hours,
            Description = fields[columns["Description"]]
        };
    }

    /// <summary>
    /// Two assignments are duplicates when they share the course, the exact due date and the
    /// title, ignoring case and spaces at either end. "Lab 3" and "Lab 4" are different.
    /// </summary>
    private static (int CourseId, DateTime DueDate, string Title) GetDuplicateKey(Assignment assignment)
    {
        return (assignment.CourseId, assignment.DueDate, assignment.Title.Trim().ToUpperInvariant());
    }

    private static string FormatDueDate(DateTime dueDate)
    {
        // Keep whole-minute deadlines compact and preserve any finer precision.
        string format = dueDate.Ticks % TimeSpan.TicksPerMinute == 0 ? DateFormat : PreciseDateFormat;
        return dueDate.ToString(format, CultureInfo.InvariantCulture);
    }

    private static DateTime ReadDueDate(string text)
    {
        CultureInfo invariant = CultureInfo.InvariantCulture;
        if (DateTime.TryParseExact(text, DateFormat, invariant, DateTimeStyles.None, out DateTime dueDate) ||
            DateTime.TryParseExact(text, PreciseDateFormat, invariant, DateTimeStyles.None, out dueDate))
            return dueDate;

        TimeOnly endOfDay = new TimeOnly(23, 59);
        if (DateOnly.TryParseExact(text, "yyyy-MM-dd", invariant, DateTimeStyles.None, out DateOnly date))
            return date.ToDateTime(endOfDay);

        // Excel uses the local date order for ambiguous dates such as 09/12/2026.
        if (DateTime.TryParse(text, CultureInfo.CurrentCulture, DateTimeStyles.None, out dueDate) ||
            DateTime.TryParse(text, invariant, DateTimeStyles.None, out dueDate))
        {
            // Only default a missing time. An explicit midnight must stay at midnight.
            if (dueDate.TimeOfDay == TimeSpan.Zero &&
                (DateOnly.TryParse(text, CultureInfo.CurrentCulture, out _) || DateOnly.TryParse(text, invariant, out _)))
                return dueDate.Date.Add(endOfDay.ToTimeSpan());

            return dueDate;
        }

        // A day-first Excel file can come from a different region than the current computer.
        if (DateTime.TryParseExact(text, "d/M/yyyy H:mm", invariant, DateTimeStyles.None, out dueDate))
            return dueDate;

        throw new ValidationException($"could not read the due date '{text}'.");
    }

    private static T ReadEnum<T>(string text) where T : struct, Enum
    {
        // Enum.TryParse alone also accepts numbers, but the CSV uses names only.
        string name = text.Trim();
        if (!Enum.GetNames<T>().Contains(name, StringComparer.OrdinalIgnoreCase))
            throw new ValidationException($"Unknown {typeof(T).Name} '{name}'.");

        return Enum.Parse<T>(name, ignoreCase: true);
    }

    /// <summary>
    /// Read one CSV record, keeping commas and line breaks inside a quoted field.
    /// A null return means the file has ended.
    /// </summary>
    private static List<string>? ReadRow(TextReader reader, out string? error)
    {
        error = null;
        if (reader.Peek() == -1) return null;

        List<string> fields = new List<string>();
        StringBuilder field = new StringBuilder();
        bool inQuotes = false;
        bool afterQuote = false;
        while (reader.Peek() != -1)
        {
            char current = (char)reader.Read();
            if (inQuotes)
            {
                if (current != '"') field.Append(current);
                else if (reader.Peek() == '"')
                {
                    reader.Read();
                    field.Append('"');
                }
                else
                {
                    inQuotes = false;
                    afterQuote = true;
                }
            }
            else if (current == ',')
            {
                fields.Add(field.ToString());
                field.Clear();
                afterQuote = false;
            }
            else if (current == '\r' || current == '\n')
            {
                if (current == '\r' && reader.Peek() == '\n') reader.Read();
                break;
            }
            else if (current == '"' && field.Length == 0 && !afterQuote)
            {
                inQuotes = true;
            }
            else if (current == '"' || afterQuote)
            {
                error = "Unexpected quote or text after a closing quote.";
                reader.ReadLine();
                break;
            }
            else
            {
                field.Append(current);
            }
        }

        if (inQuotes) error = "Missing closing quote.";
        fields.Add(field.ToString());
        return fields;
    }
}
