using AIRagEnterpriseDecisionAssistant.Application.Commands.Documents;
using AIRagEnterpriseDecisionAssistant.Application.DTOs.Documents;

namespace AIRagEnterpriseDecisionAssistant.Application.Interfaces;

public interface IDocumentService
{
    Task<UploadDocumentResponse> UploadAsync(UploadDocumentCommand command, CancellationToken cancellationToken = default);
}