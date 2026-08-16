using AIRagEnterpriseDecisionAssistant.Application.Interfaces;
using AIRagEnterpriseDecisionAssistant.Domain.Entities;

namespace AIRagEnterpriseDecisionAssistant.Application.Services;

public sealed class BusinessAnalysisService : IBusinessAnalysisService
{
    public Task<IReadOnlyList<BusinessMetric>> AnalyzeAsync(string question, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(question))
        {
            throw new ArgumentException("Question is required.", nameof(question));
        }

        throw new NotImplementedException("Business analysis will be implemented with structured business data.");
    }
}