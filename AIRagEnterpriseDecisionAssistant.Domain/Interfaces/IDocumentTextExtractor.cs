namespace AIRagEnterpriseDecisionAssistant.Domain.Interfaces;

public interface IDocumentTextExtractor
{
    Task<string> ExtractTextAsync(string filePath, CancellationToken cancellationToken = default);
}