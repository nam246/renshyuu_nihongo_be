using Microsoft.AspNetCore.Mvc;
using RenshyuuNihongoApi.DTOs.MockTest;
using RenshyuuNihongoApi.Services.MockTest;

namespace RenshyuuNihongoApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class MockTestController : ControllerBase
{
    private readonly IMockTestService _service;

    public MockTestController(IMockTestService service)
    {
        _service = service;
    }

    /// <summary>Returns mock tests without answer keys.</summary>
    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<MockTestResponseDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<MockTestResponseDto>>> FindAll(
        CancellationToken cancellationToken)
    {
        var mockTests = await _service.FindAllAsync(cancellationToken);
        return Ok(mockTests);
    }

    /// <summary>Returns a mock test by ID without answer keys.</summary>
    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(MockTestResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<MockTestResponseDto>> FindById(
        Guid id,
        CancellationToken cancellationToken)
    {
        var mockTest = await _service.FindByIdAsync(id, cancellationToken);
        return Ok(mockTest);
    }

    /// <summary>Returns the public question bank without answer keys.</summary>
    [HttpGet("questions")]
    [ProducesResponseType(typeof(IReadOnlyList<QuestionResponseDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<QuestionResponseDto>>> FindAllQuestions(
        CancellationToken cancellationToken)
    {
        var questions = await _service.FindAllQuestionAsync(cancellationToken);
        return Ok(questions);
    }

    /// <summary>Returns a question by ID without its answer key.</summary>
    [HttpGet("questions/{id:guid}")]
    [ProducesResponseType(typeof(QuestionResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<QuestionResponseDto>> FindQuestionById(
        Guid id,
        CancellationToken cancellationToken)
    {
        var question = await _service.FindQuestionByIdAsync(id, cancellationToken);
        return Ok(question);
    }
}
