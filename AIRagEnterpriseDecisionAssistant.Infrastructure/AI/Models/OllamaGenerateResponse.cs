using System.Text.Json.Serialization;

namespace AIRagEnterpriseDecisionAssistant.Infrastructure.AI.Models;

public sealed class OllamaGenerateResponse
{
    [JsonPropertyName("response")]
    public string Response { get; init; } = string.Empty;
}