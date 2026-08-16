namespace AIRagEnterpriseDecisionAssistant.Application.DTOs.Chat;

public sealed class AskQuestionRequest
{
    public required string Question { get; init; }

    public int TopK { get; init; } = 5;
}