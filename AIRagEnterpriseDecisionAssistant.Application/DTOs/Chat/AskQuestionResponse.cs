namespace AIRagEnterpriseDecisionAssistant.Application.DTOs.Chat;

public sealed class AskQuestionResponse
{
    public string Answer { get; init; } = string.Empty;

    public List<string> Sources { get; init; } = [];

    public List<string> KeyInsights { get; init; } = [];

    public List<string> Recommendations { get; init; } = [];
}