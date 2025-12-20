using Microsoft.AspNetCore.Mvc;
using OnlineSurvey.Application.DTOs;
using OnlineSurvey.Application.Interfaces;

namespace OnlineSurvey.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class SurveysController : ControllerBase
{
    private readonly ISurveyService _surveyService;
    private readonly ILogger<SurveysController> _logger;

    public SurveysController(ISurveyService surveyService, ILogger<SurveysController> logger)
    {
        _surveyService = surveyService;
        _logger = logger;
    }

    [HttpGet]
    [ProducesResponseType(typeof(List<SurveyResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll()
    {
        var surveys = await _surveyService.GetAllAsync();
        return Ok(surveys);
    }

    [HttpGet("active")]
    [ProducesResponseType(typeof(List<SurveyResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetActive()
    {
        var surveys = await _surveyService.GetActiveAsync();
        return Ok(surveys);
    }

    [HttpGet("{id}")]
    [ProducesResponseType(typeof(SurveyResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(Guid id)
    {
        var survey = await _surveyService.GetByIdAsync(id);

        if (survey == null)
            return NotFound(new { message = $"Survey com ID {id} não encontrada!" });

        return Ok(survey);
    }

    [HttpGet("{id}/details")]
    [ProducesResponseType(typeof(SurveyDetailResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetByIdWithDetails(Guid id)
    {
        var survey = await _surveyService.GetByIdWithDetailsAsync(id);

        if (survey == null)
            return NotFound(new { message = $"Survey com ID {id} não encontrada!" });

        return Ok(survey);
    }

    [HttpPost]
    [ProducesResponseType(typeof(SurveyResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Create([FromBody] SurveyRequest request)
    {
        try
        {
            var survey = await _surveyService.CreateAsync(request);
            return CreatedAtAction(nameof(GetById), new { id = survey.Id }, survey);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpPut("{id}")]
    [ProducesResponseType(typeof(SurveyResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Update(Guid id, [FromBody] SurveyRequest request)
    {
        try
        {
            var survey = await _surveyService.UpdateAsync(id, request);
            return Ok(survey);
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
        var deleted = await _surveyService.DeleteAsync(id);

        if (!deleted)
            return NotFound(new { message = $"Survey com ID {id} não encontrada" });

        return NoContent();
    }

    [HttpPost("{id}/publish")]
    [ProducesResponseType(typeof(SurveyResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Publish(Guid id)
    {
        try
        {
            var survey = await _surveyService.PublishAsync(id);
            return Ok(survey);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpPost("{id}/close")]
    [ProducesResponseType(typeof(SurveyResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Close(Guid id)
    {
        try
        {
            var survey = await _surveyService.CloseAsync(id);
            return Ok(survey);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }
}