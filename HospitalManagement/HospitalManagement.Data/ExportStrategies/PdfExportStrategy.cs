using HospitalManagement.Domain.Interfaces;
using iText.Kernel.Pdf;
using iText.Layout;
using iText.Layout.Element;

namespace HospitalManagement.Data.ExportStrategies;

// Strategy Pattern Implementation for PDF Export
public class PdfExportStrategy : IExportStrategy
{
    public string FileExtension => ".pdf";

    public async Task ExportAsync<T>(IEnumerable<T> data, string filePath)
    {
        await Task.Run(() =>
        {
            using var writer = new PdfWriter(filePath);
            using var pdf = new PdfDocument(writer);
            var document = new Document(pdf);

            var properties = typeof(T).GetProperties();
            var table = new Table(properties.Length);

            // Add headers
            foreach (var prop in properties)
            {
                table.AddHeaderCell(new Cell().Add(new Paragraph(prop.Name)));
            }

            // Add data
            foreach (var item in data)
            {
                foreach (var prop in properties)
                {
                    var value = prop.GetValue(item)?.ToString() ?? string.Empty;
                    table.AddCell(new Cell().Add(new Paragraph(value)));
                }
            }

            document.Add(table);
            document.Close();
        });
    }
}

