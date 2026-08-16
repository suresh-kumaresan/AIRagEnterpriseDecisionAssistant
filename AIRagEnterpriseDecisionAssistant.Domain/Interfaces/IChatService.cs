namespace AIRagEnterpriseDecisionAssistant.Domain.Interfaces;

public interface IChatService
{
    Task<string> GenerateAsync(
        string prompt,
        CancellationToken cancellationToken = default);
}