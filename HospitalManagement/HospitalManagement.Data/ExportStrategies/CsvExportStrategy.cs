using System.Globalization;
using System.Text;
using HospitalManagement.Domain.Interfaces;

namespace HospitalManagement.Data.ExportStrategies;

// Strategy Pattern Implementation for CSV Export
public class CsvExportStrategy : IExportStrategy
{
    public string FileExtension => ".csv";

    public async Task ExportAsync<T>(IEnumerable<T> data, string filePath)
    {
        await Task.Run(() =>
        {
            var sb = new StringBuilder();
            var properties = typeof(T).GetProperties();

            // Headers
            sb.AppendLine(string.Join(",", properties.Select(p => p.Name)));

            // Data
            foreach (var item in data)
            {
                var values = properties.Select(p =>
                {
                    var value = p.GetValue(item);
                    if (value == null) return string.Empty;
                    var str = value.ToString() ?? string.Empty;
                    // Escape commas and quotes
                    if (str.Contains(',') || str.Contains('"'))
                    {
                        str = $"\"{str.Replace("\"", "\"\"")}\"";
                    }
                    return str;
                });
                sb.AppendLine(string.Join(",", values));
            }

            File.WriteAllText(filePath, sb.ToString());
        });
    }
}

