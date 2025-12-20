using Microsoft.AspNetCore.Mvc;
using OnlineSurvey.Application.DTOs;
using OnlineSurvey.Application.Interfaces;

namespace OnlineSurvey.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AnswersController : ControllerBase
{
    private readonly IAnswerService _answerService;
    private readonly ILogger<AnswersController> _logger;

    public AnswersController(IAnswerService answerService, ILogger<AnswersController> logger)
    {
        _answerService = answerService;
        _logger = logger;
    }

    [HttpGet("{id}")]
    [ProducesResponseType(typeof(AnswerResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(Guid id)
    {
        var answer = await _answerService.GetByIdAsync(id);

        if (answer == null)
            return NotFound(new { message = $"Resposta com ID {id} não encontrada" });

        return Ok(answer);
    }

    [HttpGet("by-question/{questionId}")]
    [ProducesResponseType(typeof(List<AnswerResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetByQuestionId(Guid questionId)
    {
        var answers = await _answerService.GetByQuestionIdAsync(questionId);
        return Ok(answers);
    }

    [HttpGet("by-alternative/{alternativeId}")]
    [ProducesResponseType(typeof(List<AnswerResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetByAlternativeId(Guid alternativeId)
    {
        var answers = await _answerService.GetByAlternativeIdAsync(alternativeId);
        return Ok(answers);
    }

    [HttpPost]
    [ProducesResponseType(typeof(AnswerResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Create([FromBody] AnswerRequest request)
    {
        try
        {
            var answer = await _answerService.CreateAsync(request);
            return CreatedAtAction(nameof(GetById), new { id = answer.Id }, answer);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpDelete("{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(Guid id)
    {
        var deleted = await _answerService.DeleteAsync(id);

        if (!deleted)
            return NotFound(new { message = $"Resposta com ID {id} não encontrada" });

        return NoContent();
    }
}