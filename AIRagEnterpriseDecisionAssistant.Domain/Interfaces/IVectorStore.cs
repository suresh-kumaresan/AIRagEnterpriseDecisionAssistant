using AIRagEnterpriseDecisionAssistant.Domain.Entities;

namespace AIRagEnterpriseDecisionAssistant.Domain.Interfaces;

public interface IVectorStore
{
    Task UpsertAsync(IReadOnlyList<DocumentChunk> chunks, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<DocumentChunk>> SearchAsync(float[] embedding, int topK = 5, CancellationToken cancellationToken = default);
}