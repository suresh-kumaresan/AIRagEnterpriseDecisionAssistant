using AIRagEnterpriseDecisionAssistant.Domain.Interfaces;
using UglyToad.PdfPig;

namespace AIRagEnterpriseDecisionAssistant.Infrastructure.Documents;

public sealed class PdfTextExtractor : IDocumentTextExtractor
{
    public Task<string> ExtractTextAsync(
        string filePath,
        CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        if (string.IsNullOrWhiteSpace(filePath))
        {
            throw new ArgumentException(
                "PDF file path is required.",
                nameof(filePath));
        }

        if (!File.Exists(filePath))
        {
            throw new FileNotFoundException(
                $"PDF file was not found: {filePath}",
                filePath);
        }

        var pages = new List<string>();

        using var document = PdfDocument.Open(filePath);

        foreach (var page in document.GetPages())
        {
            cancellationToken.ThrowIfCancellationRequested();

            var text = page.Text;

            if (!string.IsNullOrWhiteSpace(text))
            {
                pages.Add(text.Trim());
            }
        }

        var extractedText = string.Join(
            Environment.NewLine + Environment.NewLine,
            pages);

        if (string.IsNullOrWhiteSpace(extractedText))
        {
            throw new InvalidOperationException(
                "No readable text was found in the PDF.");
        }

        return Task.FromResult(extractedText);
    }
}