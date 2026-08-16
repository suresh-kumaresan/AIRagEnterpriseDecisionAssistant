namespace AIRagEnterpriseDecisionAssistant.Domain.Interfaces;

public interface IDocumentChunker
{
    IReadOnlyList<string> Chunk(string text);
}