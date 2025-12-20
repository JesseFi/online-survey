using Microsoft.AspNetCore.Mvc;
using OnlineSurvey.Application.DTOs;
using OnlineSurvey.Application.Interfaces;

namespace OnlineSurvey.Api.Controllers;

[ApiController]
[Route("api/questions/{questionId}/alternatives")]
public class AlternativesController : ControllerBase
{
    private readonly IAlternativeService _alternativeService;
    private readonly ILogger<AlternativesController> _logger;

    public AlternativesController(IAlternativeService alternativeService, ILogger<AlternativesController> logger)
    {
        _alternativeService = alternativeService;
        _logger = logger;
    }

    [HttpGet]
    [ProducesResponseType(typeof(List<AlternativeDetailResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetByQuestionId(Guid questionId)
    {
        var alternatives = await _alternativeService.GetByQuestionIdAsync(questionId);
        return Ok(alternatives);
    }

    [HttpGet("{id}")]
    [ProducesResponseType(typeof(AlternativeDetailResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(Guid questionId, Guid id)
    {
        var alternative = await _alternativeService.GetByIdAsync(id);

        if (alternative == null)
            return NotFound(new { message = $"Alternativa com ID {id} não encontrada" });

        return Ok(alternative);
    }

    [HttpPost]
    [ProducesResponseType(typeof(AlternativeDetailResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Create(Guid questionId, [FromBody] AlternativeRequest request)
    {
        try
        {
            var alternative = await _alternativeService.CreateAsync(questionId, request);
            return CreatedAtAction(nameof(GetById), new { questionId, id = alternative.Id }, alternative);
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

    [HttpPut("{id}")]
    [ProducesResponseType(typeof(AlternativeDetailResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Update(Guid questionId, Guid id, [FromBody] AlternativeRequest request)
    {
        try
        {
            var alternative = await _alternativeService.UpdateAsync(id, request);
            return Ok(alternative);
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
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Delete(Guid questionId, Guid id)
    {
        try
        {
            var deleted = await _alternativeService.DeleteAsync(id);

            if (!deleted)
                return NotFound(new { message = $"Alternativa com ID {id} não encontrada" });

            return NoContent();
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }
}