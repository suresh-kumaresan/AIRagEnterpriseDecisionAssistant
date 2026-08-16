using AIRagEnterpriseDecisionAssistant.Application.DTOs.Documents;
using MediatR;

namespace AIRagEnterpriseDecisionAssistant.Application.Commands.Documents;

//public sealed record UploadDocumentCommand(UploadDocumentRequest Request) : IRequest<UploadDocumentResponse>;

//namespace AIRagEnterpriseDecisionAssistant.Application.Commands.Documents;

public sealed class UploadDocumentCommand
{
    public string FileName { get; init; } = string.Empty;

    public Stream FileStream { get; init; } = Stream.Null;
}