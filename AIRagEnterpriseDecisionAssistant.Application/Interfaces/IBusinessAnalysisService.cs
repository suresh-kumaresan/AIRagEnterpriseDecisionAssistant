using AIRagEnterpriseDecisionAssistant.Domain.Entities;

namespace AIRagEnterpriseDecisionAssistant.Application.Interfaces;

public interface IBusinessAnalysisService
{
    Task<IReadOnlyList<BusinessMetric>> AnalyzeAsync(string question, CancellationToken cancellationToken = default);
}