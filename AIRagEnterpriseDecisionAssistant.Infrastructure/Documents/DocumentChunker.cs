using AIRagEnterpriseDecisionAssistant.Domain.Interfaces;

namespace AIRagEnterpriseDecisionAssistant.Infrastructure.Documents;

public sealed class DocumentChunker : IDocumentChunker
{
    private const int DefaultChunkSize = 1000;
    private const int DefaultOverlap = 200;

    public IReadOnlyList<string> Chunk(string text)
    {
        if (string.IsNullOrWhiteSpace(text))
        {
            return Array.Empty<string>();
        }

        var chunks = new List<string>();

        var normalizedText = text.Trim();

        var startIndex = 0;

        while (startIndex < normalizedText.Length)
        {
            var remainingLength = normalizedText.Length - startIndex;

            var currentChunkSize =
                Math.Min(DefaultChunkSize, remainingLength);

            var chunk = normalizedText.Substring(
                startIndex,
                currentChunkSize);

            if (!string.IsNullOrWhiteSpace(chunk))
            {
                chunks.Add(chunk.Trim());
            }

            if (startIndex + currentChunkSize >= normalizedText.Length)
            {
                break;
            }

            startIndex += DefaultChunkSize - DefaultOverlap;
        }

        return chunks;
    }
}