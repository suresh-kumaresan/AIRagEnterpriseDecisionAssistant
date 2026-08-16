using System.Net.Http.Json;
using AIRagEnterpriseDecisionAssistant.Application.Prompts;
using AIRagEnterpriseDecisionAssistant.Domain.Interfaces;
using AIRagEnterpriseDecisionAssistant.Infrastructure.AI.Models;
using Microsoft.Extensions.Options;

namespace AIRagEnterpriseDecisionAssistant.Infrastructure.AI.Ollama;

public sealed class OllamaChatService : IChatService
{
    private readonly HttpClient _httpClient;
    private readonly OllamaOptions _options;

    public OllamaChatService(
        HttpClient httpClient,
        IOptions<OllamaOptions> options)
    {
        _httpClient = httpClient;
        _options = options.Value;
    }

    public async Task<string> GenerateAsync(
        string prompt,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(prompt))
        {
            throw new ArgumentException(
                "Prompt cannot be empty.",
                nameof(prompt));
        }

        var request = new OllamaGenerateRequest
        {
            Model = _options.ChatModel,
            System = RagSystemPrompt.Content,
            Prompt = prompt,
            Stream = false
        };

        using var response = await _httpClient.PostAsJsonAsync(
            "/api/generate",
            request,
            cancellationToken);

        response.EnsureSuccessStatusCode();

        var result =
            await response.Content.ReadFromJsonAsync<OllamaGenerateResponse>(
                cancellationToken: cancellationToken);

        if (result is null ||
            string.IsNullOrWhiteSpace(result.Response))
        {
            throw new InvalidOperationException(
                "Ollama returned an empty response.");
        }

        return result.Response.Trim();
    }
}