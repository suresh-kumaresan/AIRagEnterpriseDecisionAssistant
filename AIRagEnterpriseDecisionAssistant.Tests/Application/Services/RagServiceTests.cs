using AIRagEnterpriseDecisionAssistant.Application.DTOs.Chat;
using AIRagEnterpriseDecisionAssistant.Application.Services;
using AIRagEnterpriseDecisionAssistant.Domain.Entities;
using AIRagEnterpriseDecisionAssistant.Domain.Interfaces;

namespace AIRagEnterpriseDecisionAssistant.Tests.Application.Services;

public sealed class RagServiceTests
{
    [Fact]
    public async Task AskAsync_CompanyPerformance_ReturnsAnswerAndSource()
    {
        // Arrange
        var embeddingService = new FakeEmbeddingService();

        var vectorStore = new FakeVectorStore(
        [
            CreateChunk(
                "SuriInfoTech_Performance_2022_2025.pdf",
                """
                Revenue increased from ₹100 Cr in 2022
                to ₹162 Cr in 2025.
                Operating profit increased from ₹22 Cr
                to ₹50 Cr.
                """)
        ]);

        var chatService = new FakeChatService(
            """
            Revenue increased from ₹100 Cr in 2022 to ₹162 Cr in 2025,
            representing 62% growth. Operating profit increased from
            ₹22 Cr to ₹50 Cr, representing 128% growth.
            """);

        var service = new RagService(embeddingService, vectorStore, chatService);

        var request = new AskQuestionRequest
        {
            Question =
                "How did the company's performance change between 2022 and 2025?",
            TopK = 5
        };

        // Act
        var result = await service.AskAsync(request);

        // Assert
        Assert.NotNull(result);
        Assert.Contains("Revenue", result.Answer);
        Assert.Contains("2022", result.Answer);
        Assert.Contains("2025", result.Answer);

        Assert.Contains("SuriInfoTech_Performance_2022_2025.pdf", result.Sources);
    }

    [Fact]
    public async Task AskAsync_ResourceUtilization_ReturnsMultipleSources()
    {
        // Arrange
        var embeddingService = new FakeEmbeddingService();

        var vectorStore = new FakeVectorStore(
        [
            CreateChunk(
                "SuriInfoTech_Resource_Utilization_2022_2025.pdf",
                """
                Overall resource utilization was 77% in 2022
                and improved to 83% in 2025.
                """),

            CreateChunk(
                "SuriInfoTech_Performance_2022_2025.pdf",
                """
                Company revenue and operating profit increased
                consistently between 2022 and 2025.
                """)
        ]);

        var chatService = new FakeChatService(
            """
            Resource utilization improved from 77% in 2022
            to 83% in 2025, an improvement of 6 percentage points.
            """);

        var service = new RagService(embeddingService, vectorStore, chatService);

        var request = new AskQuestionRequest
        {
            Question =
                "How did resource utilization change between 2022 and 2025?",
            TopK = 5
        };

        // Act
        var result = await service.AskAsync(request);

        // Assert
        Assert.NotNull(result);

        Assert.Contains("77%", result.Answer);
        Assert.Contains("83%", result.Answer);

        Assert.Contains("SuriInfoTech_Resource_Utilization_2022_2025.pdf", result.Sources);

        Assert.Contains("SuriInfoTech_Performance_2022_2025.pdf", result.Sources);

        Assert.Equal(2, result.Sources.Count);
    }

    [Fact]
    public async Task AskAsync_UnknownQuestion_ReturnsGroundedResponse()
    {
        // Arrange
        var embeddingService = new FakeEmbeddingService();

        var vectorStore = new FakeVectorStore(
        [
            CreateChunk(
                "SuriInfoTech_Performance_2022_2025.pdf",
                """
                Revenue increased from ₹100 Cr in 2022
                to ₹162 Cr in 2025.
                """)
        ]);

        var chatService = new FakeChatService(
            "The provided documents do not contain sufficient information to determine the company's net profit margin in 2025.");

        var service = new RagService(embeddingService, vectorStore, chatService);

        var request = new AskQuestionRequest
        {
            Question = "What was the company's net profit margin in 2025?",
            TopK = 5
        };

        // Act
        var result = await service.AskAsync(request);

        // Assert
        Assert.NotNull(result);

        Assert.Contains("do not contain sufficient information", result.Answer, StringComparison.OrdinalIgnoreCase);

        Assert.DoesNotContain("20%", result.Answer);
    }

    private static DocumentChunk CreateChunk(
        string sourceReference,
        string content)
    {
        return new DocumentChunk
        {
            Id = Guid.NewGuid(),
            DocumentId = Guid.NewGuid(),
            ChunkIndex = 0,
            Content = content,
            SourceReference = sourceReference,
            TokenCount = content.Length
        };
    }

    private sealed class FakeEmbeddingService : IEmbeddingService
    {
        public Task<float[]> GenerateEmbeddingAsync(
            string text,
            CancellationToken cancellationToken = default)
        {
            return Task.FromResult(
                new[] { 0.1f, 0.2f, 0.3f });
        }
    }

    private sealed class FakeVectorStore : IVectorStore
    {
        private readonly IReadOnlyList<DocumentChunk> _chunks;

        public FakeVectorStore(
            IReadOnlyList<DocumentChunk> chunks)
        {
            _chunks = chunks;
        }

        public Task UpsertAsync(
            IReadOnlyList<DocumentChunk> chunks,
            CancellationToken cancellationToken = default)
        {
            return Task.CompletedTask;
        }

        public Task<IReadOnlyList<DocumentChunk>> SearchAsync(
            float[] embedding,
            int topK = 5,
            CancellationToken cancellationToken = default)
        {
            return Task.FromResult(
                (IReadOnlyList<DocumentChunk>)_chunks
                    .Take(topK)
                    .ToList());
        }
    }

    private sealed class FakeChatService : IChatService
    {
        private readonly string _answer;

        public FakeChatService(string answer)
        {
            _answer = answer;
        }

        public Task<string> GenerateAsync(
            string prompt,
            CancellationToken cancellationToken = default)
        {
            return Task.FromResult(_answer);
        }
    }
}