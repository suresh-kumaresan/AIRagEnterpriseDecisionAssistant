namespace AIRagEnterpriseDecisionAssistant.Infrastructure.AI.Models;

public sealed class OllamaGenerateRequest
{
    public string Model { get; init; } = string.Empty;

    public string Prompt { get; init; } = string.Empty;

    public string System { get; init; } = string.Empty;

    public bool Stream { get; init; }
}