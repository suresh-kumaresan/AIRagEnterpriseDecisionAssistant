using AIRagEnterpriseDecisionAssistant.Application.Commands.Documents;
using AIRagEnterpriseDecisionAssistant.Application.DTOs.Documents;
using AIRagEnterpriseDecisionAssistant.Application.Interfaces;
using AIRagEnterpriseDecisionAssistant.Domain.Entities;
using AIRagEnterpriseDecisionAssistant.Domain.Interfaces;
using static System.Net.Mime.MediaTypeNames;
namespace AIRagEnterpriseDecisionAssistant.Application.Services;

public sealed class DocumentService : IDocumentService
{
    private const long MaxFileSize = 20 * 1024 * 1024;

    private readonly IDocumentTextExtractor _textExtractor;
    private readonly IDocumentChunker _documentChunker;
    private readonly IEmbeddingService _embeddingService;
    private readonly IVectorStore _vectorStore;

    public DocumentService(
        IDocumentTextExtractor textExtractor,
        IDocumentChunker documentChunker,
        IEmbeddingService embeddingService,
        IVectorStore vectorStore)
    {
        _textExtractor = textExtractor;
        _documentChunker = documentChunker;
        _embeddingService = embeddingService;
        _vectorStore = vectorStore;
    }

    public async Task<UploadDocumentResponse> UploadAsync(
        UploadDocumentCommand command,
        CancellationToken cancellationToken = default)
    {
        Validate(command);

        var documentId = Guid.NewGuid();

        var extension = Path.GetExtension(command.FileName);

        var temporaryFilePath = Path.Combine(
            Path.GetTempPath(),
            $"{documentId}{extension}");

        try
        {
            await SaveTemporaryFileAsync(
                command.FileStream,
                temporaryFilePath,
                cancellationToken);

            var extractedText =
                await _textExtractor.ExtractTextAsync(
                    temporaryFilePath,
                    cancellationToken);

            if (string.IsNullOrWhiteSpace(extractedText))
            {
                throw new InvalidOperationException(
                    "No readable text was extracted from the document.");
            }

            var chunks =
                _documentChunker.Chunk(extractedText);

            if (chunks.Count == 0)
            {
                throw new InvalidOperationException(
                    "The document did not produce any text chunks.");
            }

            var documentChunks = new List<DocumentChunk>(
                chunks.Count);

            for (var index = 0; index < chunks.Count; index++)
            {
                cancellationToken.ThrowIfCancellationRequested();

                var content = chunks[index];

                var embedding =
                    await _embeddingService.GenerateEmbeddingAsync(
                        content,
                        cancellationToken);

                documentChunks.Add(
                    new DocumentChunk
                    {
                        Id = Guid.NewGuid(),
                        DocumentId = documentId,
                        ChunkIndex = index,
                        Content = content,
                        SourceReference = command.FileName,
                        TokenCount = EstimateTokenCount(content),
                        Embedding = embedding
                    });
            }

            await _vectorStore.UpsertAsync(
                documentChunks,
                cancellationToken);

            return new UploadDocumentResponse
            {
                DocumentId = documentId,
                FileName = command.FileName,
                ChunkCount = documentChunks.Count,
                Message =
                    "Document uploaded, processed, embedded and indexed successfully."
            };
        }
        finally
        {
            DeleteTemporaryFile(temporaryFilePath);
        }
    }

    private static void Validate(
        UploadDocumentCommand command)
    {
        if (command is null)
        {
            throw new ArgumentNullException(nameof(command));
        }

        if (string.IsNullOrWhiteSpace(command.FileName))
        {
            throw new ArgumentException(
                "File name is required.",
                nameof(command));
        }

        if (command.FileStream == Stream.Null)
        {
            throw new ArgumentException(
                "File stream is required.",
                nameof(command));
        }

        var extension =
            Path.GetExtension(command.FileName);

        if (!string.Equals(
                extension,
                ".pdf",
                StringComparison.OrdinalIgnoreCase))
        {
            throw new ArgumentException(
                "Only PDF files are supported.",
                nameof(command));
        }

        if (command.FileStream.CanSeek &&
            command.FileStream.Length > MaxFileSize)
        {
            throw new ArgumentException(
                "The maximum supported file size is 20 MB.",
                nameof(command));
        }
    }

    private static async Task SaveTemporaryFileAsync(
        Stream source,
        string destination,
        CancellationToken cancellationToken)
    {
        await using var fileStream =
            new FileStream(
                destination,
                FileMode.Create,
                FileAccess.Write,
                FileShare.None);

        await source.CopyToAsync(
            fileStream,
            cancellationToken);
    }

    private static void DeleteTemporaryFile(
        string filePath)
    {
        try
        {
            if (File.Exists(filePath))
            {
                File.Delete(filePath);
            }
        }
        catch
        {
            // Do not hide the original processing exception.
        }
    }

    private static int EstimateTokenCount(string text)
    {
        if (string.IsNullOrWhiteSpace(text))
        {
            return 0;
        }

        // Simple approximation for our prototype.
        return text
            .Split(
                Array.Empty<char>(),
                StringSplitOptions.RemoveEmptyEntries)
            .Length;
    }
}