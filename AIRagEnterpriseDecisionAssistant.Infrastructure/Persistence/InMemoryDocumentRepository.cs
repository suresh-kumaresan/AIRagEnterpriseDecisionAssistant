using System.Collections.Concurrent;
using AIRagEnterpriseDecisionAssistant.Domain.Entities;
using AIRagEnterpriseDecisionAssistant.Domain.Interfaces;

namespace AIRagEnterpriseDecisionAssistant.Infrastructure.Persistence;

public sealed class InMemoryDocumentRepository : IDocumentRepository
{
    private readonly ConcurrentDictionary<Guid, Document> _documents = [];

    public Task<Document?> GetByIdAsync(Guid documentId, CancellationToken cancellationToken = default)
    {
        _documents.TryGetValue(documentId, out var document);

        return Task.FromResult(document);
    }

    public Task AddAsync(Document document, CancellationToken cancellationToken = default)
    {
        _documents[document.Id] = document;

        return Task.CompletedTask;
    }
}