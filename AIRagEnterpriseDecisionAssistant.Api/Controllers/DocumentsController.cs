using AIRagEnterpriseDecisionAssistant.Application.Commands.Documents;
using AIRagEnterpriseDecisionAssistant.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace AIRagEnterpriseDecisionAssistant.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class DocumentsController : ControllerBase
{
    private readonly IDocumentService _documentService;

    public DocumentsController(
        IDocumentService documentService)
    {
        _documentService = documentService;
    }

    [HttpPost("upload")]
    [Consumes("multipart/form-data")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> Upload(
        IFormFile file,
        CancellationToken cancellationToken)
    {
        if (file is null || file.Length == 0)
        {
            return BadRequest(
                new
                {
                    message = "A PDF file is required."
                });
        }

        await using var stream =
            file.OpenReadStream();

        var command = new UploadDocumentCommand
        {
            FileName = file.FileName,
            FileStream = stream
        };

        var response =
            await _documentService.UploadAsync(
                command,
                cancellationToken);

        return Ok(response);
    }
}