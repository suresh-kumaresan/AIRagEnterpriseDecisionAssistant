namespace AIRagEnterpriseDecisionAssistant.Domain.Entities;

public sealed class BusinessMetric
{
    public Guid Id { get; init; }

    public int Year { get; init; }

    public string MetricName { get; init; } = string.Empty;

    public decimal Value { get; init; }

    public string Unit { get; init; } = string.Empty;

    public string BusinessArea { get; init; } = string.Empty;

    public string SourceReference { get; init; } = string.Empty;
}