using StudyTrack.Models;

namespace StudyTrack.Services;

public interface IDataTransferService
{
    void ExportAssignmentsToCsv(string filePath);
    ImportResult ImportAssignmentsFromCsv(string filePath);
}
