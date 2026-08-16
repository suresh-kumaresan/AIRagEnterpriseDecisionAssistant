using System.Net.Http.Json;
using AIRagEnterpriseDecisionAssistant.Domain.Interfaces;
using AIRagEnterpriseDecisionAssistant.Infrastructure.AI.Models;
using Microsoft.Extensions.Options;

namespace AIRagEnterpriseDecisionAssistant.Infrastructure.AI.Ollama;

public sealed class OllamaEmbeddingService : IEmbeddingService
{
    private readonly HttpClient _httpClient;
    private readonly OllamaOptions _options;

    public OllamaEmbeddingService(HttpClient httpClient, IOptions<OllamaOptions> options)
    {
        _httpClient = httpClient;
        _options = options.Value;
    }

    public async Task<float[]> GenerateEmbeddingAsync(string text, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(text))
        {
            throw new ArgumentException(
                "Text cannot be empty.",
                nameof(text));
        }

        var request = new OllamaEmbeddingRequest
        {
            Model = _options.EmbeddingModel,
            Input = text
        };

        using var response = await _httpClient.PostAsJsonAsync(
            "/api/embed",
            request,
            cancellationToken);

        if (!response.IsSuccessStatusCode)
        {
            var error = await response.Content.ReadAsStringAsync(
                cancellationToken);

            throw new HttpRequestException(
                $"Ollama embedding request failed. " +
                $"Status: {(int)response.StatusCode} " +
                $"{response.StatusCode}. " +
                $"Response: {error}");
        }

        var result = await response.Content.ReadFromJsonAsync<OllamaEmbeddingResponse>(cancellationToken: cancellationToken);

        if (result is null ||
            result.Embeddings is null ||
            result.Embeddings.Length == 0 ||
            result.Embeddings[0] is null ||
            result.Embeddings[0].Length == 0)
        {
            throw new InvalidOperationException(
                "Ollama returned an empty embedding.");
        }

        return result.Embeddings[0];
    }
}