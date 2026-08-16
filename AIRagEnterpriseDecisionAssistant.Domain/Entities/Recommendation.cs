namespace AIRagEnterpriseDecisionAssistant.Domain.Entities;

public sealed class Recommendation
{
    public string Title { get; init; } = string.Empty;

    public string RecommendationText { get; init; } = string.Empty;

    public string Reasoning { get; init; } = string.Empty;

    public List<string> Evidence { get; init; } = [];

    public string Confidence { get; init; } = string.Empty;
}