using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RenshyuuNihongoApi.DTOs;
using RenshyuuNihongoApi.Services.Review;

namespace RenshyuuNihongoApi.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class ReviewController : ControllerBase
{
    private readonly IReviewService _service;

    public ReviewController(IReviewService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<IActionResult> FindAll(
        [FromQuery] QueryParams queryParams,
        CancellationToken cancellationToken)
    {
        var userId = GetCurrentUserId();
        return Ok(await _service.FindAllAsync(userId, queryParams, cancellationToken));
    }

    [HttpGet("vocabulary")]
    public async Task<IActionResult> FindReviewedVocabulary(
        [FromQuery] QueryParams queryParams,
        CancellationToken cancellationToken)
    {
        var userId = GetCurrentUserId();
        return Ok(await _service.FindReviewedVocabularyAsync(userId, queryParams, cancellationToken));
    }

    [HttpGet("grammar")]
    public async Task<IActionResult> FindReviewedGrammar(
        [FromQuery] QueryParams queryParams,
        CancellationToken cancellationToken)
    {
        var userId = GetCurrentUserId();
        return Ok(await _service.FindReviewedGrammarAsync(userId, queryParams, cancellationToken));
    }

    [HttpGet("kanji")]
    public async Task<IActionResult> FindReviewedKanji(
        [FromQuery] QueryParams queryParams,
        CancellationToken cancellationToken)
    {
        var userId = GetCurrentUserId();
        return Ok(await _service.FindReviewedKanjiAsync(userId, queryParams, cancellationToken));
    }

    [HttpPost("vocabulary/{vocabularyId:guid}")]
    public async Task<IActionResult> SaveVocabulary(Guid vocabularyId, CancellationToken cancellationToken)
    {
        var userId = GetCurrentUserId();
        var result = await _service.SaveVocabularyAsync(userId, vocabularyId, cancellationToken);
        return Created($"/api/bookmark/{result.Id}", result);
    }

    [HttpPost("grammar/{grammarId:guid}")]
    public async Task<IActionResult> SaveGrammar(Guid grammarId, CancellationToken cancellationToken)
    {
        var userId = GetCurrentUserId();
        var result = await _service.SaveGrammarAsync(userId, grammarId, cancellationToken);
        return Created($"/api/bookmark/{result.Id}", result);
    }

    [HttpPost("kanji/{kanjiId:guid}")]
    public async Task<IActionResult> SaveKanji(Guid kanjiId, CancellationToken cancellationToken)
    {
        var userId = GetCurrentUserId();
        var result = await _service.SaveKanjiAsync(userId, kanjiId, cancellationToken);
        return Created($"/api/bookmark/{result.Id}", result);
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Unsave(Guid id, CancellationToken cancellationToken)
    {
        var userId = GetCurrentUserId();
        var deleted = await _service.UnsaveAsync(userId, id, cancellationToken);
        return deleted ? NoContent() : NotFound();
    }

    [HttpDelete("vocabulary/{vocabularyId:guid}")]
    public async Task<IActionResult> UnsaveVocabulary(Guid vocabularyId, CancellationToken cancellationToken)
    {
        var userId = GetCurrentUserId();
        var deleted = await _service.UnsaveVocabularyAsync(userId, vocabularyId, cancellationToken);
        return deleted ? NoContent() : NotFound();
    }

    [HttpDelete("grammar/{grammarId:guid}")]
    public async Task<IActionResult> UnsaveGrammar(Guid grammarId, CancellationToken cancellationToken)
    {
        var userId = GetCurrentUserId();
        var deleted = await _service.UnsaveGrammarAsync(userId, grammarId, cancellationToken);
        return deleted ? NoContent() : NotFound();
    }

    [HttpDelete("kanji/{kanjiId:guid}")]
    public async Task<IActionResult> UnsaveKanji(Guid kanjiId, CancellationToken cancellationToken)
    {
        var userId = GetCurrentUserId();
        var deleted = await _service.UnsaveKanjiAsync(userId, kanjiId, cancellationToken);
        return deleted ? NoContent() : NotFound();
    }

    private Guid GetCurrentUserId()
    {
        var rawUserId = User.FindFirstValue(ClaimTypes.NameIdentifier)
                        ?? User.FindFirstValue(JwtRegisteredClaimNames.Sub);

        if (!Guid.TryParse(rawUserId, out var userId))
        {
            throw new UnauthorizedAccessException("Invalid or missing user identifier in token.");
        }

        return userId;
    }
}
