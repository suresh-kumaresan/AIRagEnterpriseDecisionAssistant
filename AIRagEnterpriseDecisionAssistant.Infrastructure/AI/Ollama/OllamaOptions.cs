namespace AIRagEnterpriseDecisionAssistant.Infrastructure.AI.Ollama;

public sealed class OllamaOptions
{
    public string BaseUrl { get; set; } = "http://localhost:11434";

    public string ChatModel { get; set; } = "llama3.1:latest";

    public string EmbeddingModel { get; set; } = "nomic-embed-text";
}