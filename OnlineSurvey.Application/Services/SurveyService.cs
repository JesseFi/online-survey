using Microsoft.EntityFrameworkCore;
using OnlineSurvey.Application.DTOs;
using OnlineSurvey.Application.Interfaces;
using OnlineSurvey.Data;
using OnlineSurvey.Domain.Entities;
using OnlineSurvey.Domain.Enums;

namespace OnlineSurvey.Application.Services;

public class SurveyService : ISurveyService
{
    private readonly AppDbContext _context;

    public SurveyService(AppDbContext context)
    {
        _context = context;
    }
    public async Task<SurveyResponse?> GetByIdAsync(Guid id)
    {
        var survey = await _context.Surveys
            .FirstOrDefaultAsync(s => s.Id == id);

        return survey == null ? null : MapToResponse(survey);
    }

    public async Task<SurveyDetailResponse?> GetByIdWithDetailsAsync(Guid id)
    {
        var survey = await _context.Surveys
            .Include(s => s.Questions)
                .ThenInclude(q => q.Alternatives)
            .FirstOrDefaultAsync(s => s.Id == id);

        return survey == null ? null : MapToDetailResponse(survey);
    }

    public async Task<List<SurveyResponse>> GetAllAsync()
    {
        var surveys = await _context.Surveys
            .OrderByDescending(s => s.CreatedAt)
            .ToListAsync();

        return surveys.Select(MapToResponse).ToList();
    }

    public async Task<List<SurveyResponse>> GetActiveAsync()
    {
        var surveys = await _context.Surveys
            .Where(s => s.Status == SurveyStatus.Published)
            .OrderByDescending(s => s.CreatedAt)
            .ToListAsync();

        return surveys.Select(MapToResponse).ToList();
    }

    public async Task<SurveyResponse> CreateAsync(SurveyRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Title))
            throw new ArgumentException("O título é obrigatório");

        var survey = new Survey
        {
            Id = Guid.NewGuid(),
            Title = request.Title,
            Description = request.Description,
            Status = SurveyStatus.Draft,
            CreatedAt = DateTime.UtcNow
        };

        await _context.Surveys.AddAsync(survey);
        await _context.SaveChangesAsync();

        return MapToResponse(survey);
    }

    public async Task<SurveyResponse> UpdateAsync(Guid id, SurveyRequest request)
    {
        var survey = await _context.Surveys
            .FirstOrDefaultAsync(s => s.Id == id);

        if (survey == null)
            throw new KeyNotFoundException($"Survey com ID {id} não encontrada");

        if (survey.Status == SurveyStatus.Closed)
            throw new InvalidOperationException("Não é possível editar uma survey encerrada");

        if (string.IsNullOrWhiteSpace(request.Title))
            throw new ArgumentException("O título é obrigatório");

        survey.Title = request.Title;
        survey.Description = request.Description;

        _context.Surveys.Update(survey);
        await _context.SaveChangesAsync();

        return MapToResponse(survey);
    }

    public async Task<bool> DeleteAsync(Guid id)
    {
        var survey = await _context.Surveys
            .FirstOrDefaultAsync(s => s.Id == id);

        if (survey == null)
            return false;

        _context.Surveys.Remove(survey);
        await _context.SaveChangesAsync();

        return true;
    }
    public async Task<SurveyResponse> PublishAsync(Guid id)
    {
        var survey = await _context.Surveys
            .Include(s => s.Questions)
                .ThenInclude(q => q.Alternatives)
            .FirstOrDefaultAsync(s => s.Id == id);

        if (survey == null)
            throw new KeyNotFoundException($"Survey com ID {id} não encontrada");

        if (survey.Status == SurveyStatus.Published)
            throw new InvalidOperationException("A survey já está ativa");

        if (survey.Status == SurveyStatus.Closed)
            throw new InvalidOperationException("Não é possível reativar uma survey encerrada");

        if (!survey.Questions.Any())
            throw new InvalidOperationException("A survey precisa ter pelo menos uma pergunta");

        if (survey.Questions.Any(q => !q.Alternatives.Any()))
            throw new InvalidOperationException("Todas as perguntas precisam ter alternativas");

        survey.Status = SurveyStatus.Published;
        _context.Surveys.Update(survey);
        await _context.SaveChangesAsync();

        return MapToResponse(survey);
    }

    public async Task<SurveyResponse> CloseAsync(Guid id)
    {
        var survey = await _context.Surveys
            .FirstOrDefaultAsync(s => s.Id == id);

        if (survey == null)
            throw new KeyNotFoundException($"Survey com ID {id} não encontrada");

        if (survey.Status == SurveyStatus.Closed)
            throw new InvalidOperationException("A survey já está encerrada");

        survey.Status = SurveyStatus.Closed;
        survey.ClosedAt = DateTime.UtcNow;

        _context.Surveys.Update(survey);
        await _context.SaveChangesAsync();

        return MapToResponse(survey);
    }

    private SurveyResponse MapToResponse(Survey survey)
    {
        return new SurveyResponse
        {
            Id = survey.Id,
            Title = survey.Title,
            Description = survey.Description,
            Status = survey.Status,
            CreatedAt = survey.CreatedAt,
            ClosedAt = survey.ClosedAt
        };
    }

    private SurveyDetailResponse MapToDetailResponse(Survey survey)
    {
        return new SurveyDetailResponse
        {
            Id = survey.Id,
            Title = survey.Title,
            Description = survey.Description,
            Status = survey.Status,
            CreatedAt = survey.CreatedAt,
            ClosedAt = survey.ClosedAt,
            Questions = survey.Questions.Select(q => new QuestionResponse
            {
                Id = q.Id,
                Statement = q.Statement,
                Alternatives = q.Alternatives.Select(a => new AlternativeResponse
                {
                    Id = a.Id,
                    Description = a.Description
                }).ToList()
            }).ToList()
        };
    }
}