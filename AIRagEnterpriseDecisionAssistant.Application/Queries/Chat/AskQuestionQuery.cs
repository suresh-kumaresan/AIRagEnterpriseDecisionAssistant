using AIRagEnterpriseDecisionAssistant.Application.DTOs.Chat;
using MediatR;

namespace AIRagEnterpriseDecisionAssistant.Application.Queries.Chat;

public sealed record AskQuestionQuery(AskQuestionRequest Request) : IRequest<AskQuestionResponse>;