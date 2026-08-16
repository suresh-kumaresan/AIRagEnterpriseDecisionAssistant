using System.Text;
using AIRagEnterpriseDecisionAssistant.Application.DTOs.Chat;
using AIRagEnterpriseDecisionAssistant.Application.Interfaces;
using AIRagEnterpriseDecisionAssistant.Domain.Entities;
using AIRagEnterpriseDecisionAssistant.Domain.Interfaces;

namespace AIRagEnterpriseDecisionAssistant.Application.Services;

public sealed class RagService : IRagService
{
    private readonly IEmbeddingService _embeddingService;
    private readonly IVectorStore _vectorStore;
    private readonly IChatService _chatService;

    public RagService(
        IEmbeddingService embeddingService,
        IVectorStore vectorStore,
        IChatService chatService)
    {
        _embeddingService = embeddingService;
        _vectorStore = vectorStore;
        _chatService = chatService;
    }

    public async Task<AskQuestionResponse> AskAsync(
        AskQuestionRequest request,
        CancellationToken cancellationToken = default)
    {
        if (request is null)
        {
            throw new ArgumentNullException(nameof(request));
        }

        if (string.IsNullOrWhiteSpace(request.Question))
        {
            throw new ArgumentException(
                "Question is required.",
                nameof(request));
        }

        var topK = Math.Clamp(request.TopK, 1, 10);

        // 1. Generate embedding for the user's question.
        var queryEmbedding =
            await _embeddingService.GenerateEmbeddingAsync(
                request.Question,
                cancellationToken);

        // 2. Search Qdrant for the most relevant chunks.
        var chunks =
            await _vectorStore.SearchAsync(
                queryEmbedding,
                topK,
                cancellationToken);

        if (chunks.Count == 0)
        {
            return new AskQuestionResponse
            {
                Answer = "I could not find relevant information in the uploaded documents.",
                Sources = [],
                KeyInsights = [],
                Recommendations = []
            };
        }

        // 3. Build the context that will be supplied to the LLM.
        var context = BuildContext(chunks);

        // 4. Build the RAG prompt.
        var prompt = BuildPrompt(
            request.Question,
            context);

        // 5. Generate the grounded answer using the chat model.
        var answer =
            await _chatService.GenerateAsync(
                prompt,
                cancellationToken);

        // 6. Extract source references.
        var sources = chunks
            .Select(chunk => chunk.SourceReference)
            .Where(source => !string.IsNullOrWhiteSpace(source))
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToList();

        return new AskQuestionResponse
        {
            Answer = answer,
            Sources = sources,
            KeyInsights = [],
            Recommendations = []
        };
    }

    private static string BuildContext(
        IReadOnlyList<DocumentChunk> chunks)
    {
        var builder = new StringBuilder();

        foreach (var chunk in chunks.OrderBy(c => c.ChunkIndex))
        {
            builder.AppendLine(
                $"[Source: {chunk.SourceReference}, Chunk: {chunk.ChunkIndex}]");

            builder.AppendLine(chunk.Content);

            builder.AppendLine();
        }

        return builder.ToString().Trim();
    }

    private static string BuildPrompt(
        string question,
        string context)
    {
        return $"""
            Answer the user's question using ONLY the information
            provided in the context below.

            If the answer cannot be determined from the context,
            clearly state that the information is not available
            in the provided documents.

            Do not invent facts, figures, dates, percentages,
            names, or recommendations that are not supported
            by the context.

            User Question:
            {question}

            Context:
            {context}

            Provide a clear, concise and business-oriented answer.
            """;
    }
}