using Microsoft.AspNetCore.Mvc;
using OnlineSurvey.Application.DTOs;
using OnlineSurvey.Application.Interfaces;

namespace OnlineSurvey.Api.Controllers;

[ApiController]
[Route("api/surveys/{surveyId}/questions")]
public class QuestionsController : ControllerBase
{
    private readonly IQuestionService _questionService;
    private readonly ILogger<QuestionsController> _logger;

    public QuestionsController(IQuestionService questionService, ILogger<QuestionsController> logger)
    {
        _questionService = questionService;
        _logger = logger;
    }

    [HttpGet]
    [ProducesResponseType(typeof(List<QuestionDetailResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetBySurveyId(Guid surveyId)
    {
        var questions = await _questionService.GetBySurveyIdAsync(surveyId);
        return Ok(questions);
    }

    [HttpGet("{id}")]
    [ProducesResponseType(typeof(QuestionDetailResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(Guid surveyId, Guid id)
    {
        var question = await _questionService.GetByIdAsync(id);

        if (question == null)
            return NotFound(new { message = $"Pergunta com ID {id} não encontrada" });

        return Ok(question);
    }

    [HttpGet("{id}/details")]
    [ProducesResponseType(typeof(QuestionDetailResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetByIdWithAlternatives(Guid surveyId, Guid id)
    {
        var question = await _questionService.GetByIdWithAlternativesAsync(id);

        if (question == null)
            return NotFound(new { message = $"Pergunta com ID {id} não encontrada" });

        return Ok(question);
    }

    [HttpPost]
    [ProducesResponseType(typeof(QuestionDetailResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Create(Guid surveyId, [FromBody] QuestionRequest request)
    {
        try
        {
            var question = await _questionService.CreateAsync(surveyId, request);
            return CreatedAtAction(nameof(GetById), new { surveyId, id = question.Id }, question);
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
    [ProducesResponseType(typeof(QuestionDetailResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Update(Guid surveyId, Guid id, [FromBody] QuestionRequest request)
    {
        try
        {
            var question = await _questionService.UpdateAsync(id, request);
            return Ok(question);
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
    public async Task<IActionResult> Delete(Guid surveyId, Guid id)
    {
        try
        {
            var deleted = await _questionService.DeleteAsync(id);

            if (!deleted)
                return NotFound(new { message = $"Pergunta com ID {id} não encontrada" });

            return NoContent();
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }
}