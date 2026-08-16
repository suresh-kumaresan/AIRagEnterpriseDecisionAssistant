using AIRagEnterpriseDecisionAssistant.Application.DTOs.Chat;

namespace AIRagEnterpriseDecisionAssistant.Application.Interfaces;

public interface IRagService
{
    Task<AskQuestionResponse> AskAsync(AskQuestionRequest request, CancellationToken cancellationToken = default);
}