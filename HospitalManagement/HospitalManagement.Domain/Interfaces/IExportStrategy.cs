namespace HospitalManagement.Domain.Interfaces;

// Strategy Pattern for export functionality
public interface IExportStrategy
{
    Task ExportAsync<T>(IEnumerable<T> data, string filePath);
    string FileExtension { get; }
}

