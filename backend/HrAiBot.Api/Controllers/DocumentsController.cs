using HrAiBot.Api.Models.Dtos;
using HrAiBot.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace HrAiBot.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class DocumentsController(IDocumentService documentService) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<DocumentInfoDto>>> List(CancellationToken cancellationToken)
    {
        var documents = await documentService.ListAsync(cancellationToken);
        return Ok(documents);
    }

    [HttpGet("{id}/download")]
    public async Task<IActionResult> Download(string id, CancellationToken cancellationToken)
    {
        if (!Guid.TryParseExact(id, "N", out var documentId) && !Guid.TryParse(id, out documentId))
        {
            return BadRequest(new { error = "Invalid document id." });
        }

        var file = await documentService.GetFileAsync(documentId, cancellationToken);
        if (file is null)
        {
            return NotFound(new { error = "Original file is not available for download. Re-upload the document." });
        }

        return File(file.Content, file.ContentType, file.FileName);
    }

    [HttpPost("upload")]
    [RequestSizeLimit(20_000_000)]
    public async Task<ActionResult<UploadResponseDto>> Upload(IFormFile file, CancellationToken cancellationToken)
    {
        if (file is null || file.Length == 0)
        {
            return BadRequest(new { error = "A non-empty file is required." });
        }

        try
        {
            await using var stream = file.OpenReadStream();
            var document = await documentService.UploadAsync(stream, file.FileName, file.ContentType, cancellationToken);
            return Ok(new UploadResponseDto { Document = document });
        }
        catch (Exception ex) when (ex is NotSupportedException or InvalidOperationException)
        {
            return BadRequest(new { error = ex.Message });
        }
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(string id, CancellationToken cancellationToken)
    {
        if (!Guid.TryParseExact(id, "N", out var documentId) && !Guid.TryParse(id, out documentId))
        {
            return BadRequest(new { error = "Invalid document id." });
        }

        var deleted = await documentService.DeleteAsync(documentId, cancellationToken);
        return deleted ? NoContent() : NotFound();
    }
}
