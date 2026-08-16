using AIRagEnterpriseDecisionAssistant.Domain.Entities;

namespace AIRagEnterpriseDecisionAssistant.Domain.Interfaces;

public interface IDocumentRepository
{
    Task<Document?> GetByIdAsync(Guid documentId, CancellationToken cancellationToken = default);

    Task AddAsync(Document document, CancellationToken cancellationToken = default);
}