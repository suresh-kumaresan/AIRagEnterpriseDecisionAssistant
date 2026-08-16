using AIRagEnterpriseDecisionAssistant.Application.DTOs;
using AIRagEnterpriseDecisionAssistant.Application.DTOs.Chat;
using AIRagEnterpriseDecisionAssistant.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace AIRagEnterpriseDecisionAssistant.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class RagController : ControllerBase
{
    private readonly IRagService _ragService;

    public RagController(IRagService ragService)
    {
        _ragService = ragService;
    }

    [HttpPost("ask")]
    public async Task<ActionResult<AskQuestionResponse>> Ask(
        [FromBody] AskQuestionRequest request,
        CancellationToken cancellationToken)
    {
        var response = await _ragService.AskAsync(
            request,
            cancellationToken);

        return Ok(response);
    }
}