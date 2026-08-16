using AIRagEnterpriseDecisionAssistant.Domain.Entities;

namespace AIRagEnterpriseDecisionAssistant.Application.Interfaces;

public interface IRecommendationService
{
    Task<Recommendation> GenerateAsync(string question, IReadOnlyList<RetrievedContext> contexts, IReadOnlyList<BusinessMetric> metrics,
        CancellationToken cancellationToken = default);
}