using HospitalManagement.Domain.Interfaces;

namespace HospitalManagement.Data.ExportStrategies;

// Factory Pattern for Export Strategies
public static class ExportStrategyFactory
{
    public static IExportStrategy CreateStrategy(ExportType type)
    {
        return type switch
        {
            ExportType.PDF => new PdfExportStrategy(),
            ExportType.CSV => new CsvExportStrategy(),
            _ => throw new ArgumentException($"Unknown export type: {type}")
        };
    }
}

public enum ExportType
{
    PDF,
    CSV
}

