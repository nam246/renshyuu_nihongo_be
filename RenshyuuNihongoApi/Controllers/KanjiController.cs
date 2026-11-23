using Microsoft.AspNetCore.Mvc;
using RenshyuuNihongoApi.DTOs;
using RenshyuuNihongoApi.Services.Kanji;

namespace RenshyuuNihongoApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class KanjiController : ControllerBase
{
    private readonly ILogger<KanjiController> _logger;
    private readonly IKanjiService _service;

    public KanjiController(ILogger<KanjiController> logger, IKanjiService service)
    {
        _logger = logger;
        _service = service;
    }
    
    [HttpGet]
    public async Task<IActionResult> FindAll([FromQuery] KanjiQueryParams queryParams, CancellationToken cancellationToken)
    {
        return Ok(await _service.FindAllAsync(queryParams, cancellationToken));
    }
}