using HrAiBot.Api.Models.Dtos;
using HrAiBot.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace HrAiBot.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class ChatController(IChatService chatService) : ControllerBase
{
    [HttpPost]
    public async Task<ActionResult<ChatResponseDto>> Ask([FromBody] ChatRequestDto request, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.Question))
        {
            return BadRequest(new { error = "Question is required." });
        }

        try
        {
            var response = await chatService.AskAsync(request.Question, request.Language, cancellationToken);
            return Ok(response);
        }
        catch (OperationCanceledException) when (!cancellationToken.IsCancellationRequested)
        {
            return StatusCode(StatusCodes.Status504GatewayTimeout, new
            {
                error = "Ollama timed out generating an answer. Try again, or use a smaller/faster model."
            });
        }
        catch (HttpRequestException ex)
        {
            return StatusCode(StatusCodes.Status503ServiceUnavailable, new
            {
                error = "Cannot reach Ollama. Make sure Ollama is running and models are pulled.",
                detail = ex.Message
            });
        }
    }
}
