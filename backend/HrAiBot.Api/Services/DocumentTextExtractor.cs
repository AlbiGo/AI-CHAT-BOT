using System.Text;
using DocumentFormat.OpenXml.Packaging;
using UglyToad.PdfPig;

namespace HrAiBot.Api.Services;

public interface IDocumentTextExtractor
{
    string ExtractText(Stream stream, string fileName);
}

public sealed class DocumentTextExtractor : IDocumentTextExtractor
{
    public string ExtractText(Stream stream, string fileName)
    {
        var extension = Path.GetExtension(fileName).ToLowerInvariant();

        return extension switch
        {
            ".txt" or ".md" or ".csv" => ReadPlainText(stream),
            ".pdf" => ExtractPdf(stream),
            ".docx" => ExtractDocx(stream),
            _ => throw new NotSupportedException($"Unsupported file type: {extension}. Use .txt, .md, .pdf, or .docx.")
        };
    }

    private static string ReadPlainText(Stream stream)
    {
        using var reader = new StreamReader(stream, Encoding.UTF8, detectEncodingFromByteOrderMarks: true, leaveOpen: true);
        return reader.ReadToEnd();
    }

    private static string ExtractPdf(Stream stream)
    {
        using var document = PdfDocument.Open(stream);
        var builder = new StringBuilder();

        foreach (var page in document.GetPages())
        {
            builder.AppendLine(page.Text);
        }

        return builder.ToString();
    }

    private static string ExtractDocx(Stream stream)
    {
        using var memory = new MemoryStream();
        stream.CopyTo(memory);
        memory.Position = 0;

        using var word = WordprocessingDocument.Open(memory, false);
        var body = word.MainDocumentPart?.Document?.Body;
        return body?.InnerText ?? string.Empty;
    }
}
