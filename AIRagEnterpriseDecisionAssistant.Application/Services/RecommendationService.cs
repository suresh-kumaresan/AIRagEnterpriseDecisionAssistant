using AIRagEnterpriseDecisionAssistant.Application.Interfaces;
using AIRagEnterpriseDecisionAssistant.Domain.Entities;

namespace AIRagEnterpriseDecisionAssistant.Application.Services;

public sealed class RecommendationService : IRecommendationService
{
    public Task<Recommendation> GenerateAsync(string question, IReadOnlyList<RetrievedContext> contexts,
        IReadOnlyList<BusinessMetric> metrics, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(question))
        {
            throw new ArgumentException("Question is required.", nameof(question));
        }

        throw new NotImplementedException("AI recommendation generation will be implemented with Ollama.");
    }
}