using Microsoft.EntityFrameworkCore;
using OnlineSurvey.Application.DTOs;
using OnlineSurvey.Application.Interfaces;
using OnlineSurvey.Data;
using OnlineSurvey.Domain.Entities;
using OnlineSurvey.Domain.Enums;

namespace OnlineSurvey.Application.Services;

public class AlternativeService : IAlternativeService
{
    private readonly AppDbContext _context;

    public AlternativeService(AppDbContext context)
    {
        _context = context;
    }
    public async Task<AlternativeDetailResponse?> GetByIdAsync(Guid id)
    {
        var alternative = await _context.Alternatives
            .FirstOrDefaultAsync(a => a.Id == id);

        return alternative == null ? null : MapToDetailResponse(alternative);
    }

    public async Task<List<AlternativeDetailResponse>> GetByQuestionIdAsync(Guid questionId)
    {
        var alternatives = await _context.Alternatives
            .Where(a => a.QuestionId == questionId)
            .ToListAsync();

        return alternatives.Select(MapToDetailResponse).ToList();
    }
    public async Task<AlternativeDetailResponse> CreateAsync(Guid questionId, AlternativeRequest request)
    {
        var question = await _context.Questions
            .Include(q => q.Alternatives)
            .FirstOrDefaultAsync(q => q.Id == questionId);

        if (question == null)
            throw new KeyNotFoundException($"Pergunta com ID {questionId} não encontrada");

        var survey = await _context.Surveys.FindAsync(question.SurveyId);
        if (survey?.Status == SurveyStatus.Closed)
            throw new InvalidOperationException("Não é possível adicionar alternativas a uma survey encerrada");

        if (string.IsNullOrWhiteSpace(request.Description))
            throw new ArgumentException("A descrição da alternativa é obrigatória");

        var alternative = new Alternative
        {
            Id = Guid.NewGuid(),
            QuestionId = questionId,
            Description = request.Description
        };

        await _context.Alternatives.AddAsync(alternative);
        await _context.SaveChangesAsync();

        return MapToDetailResponse(alternative);
    }

    public async Task<AlternativeDetailResponse> UpdateAsync(Guid id, AlternativeRequest request)
    {
        var alternative = await _context.Alternatives
            .FirstOrDefaultAsync(a => a.Id == id);

        if (alternative == null)
            throw new KeyNotFoundException($"Alternativa com ID {id} não encontrada");

        var question = await _context.Questions.FindAsync(alternative.QuestionId);
        var survey = await _context.Surveys.FindAsync(question?.SurveyId);
        if (survey?.Status == SurveyStatus.Closed)
            throw new InvalidOperationException("Não é possível editar alternativas de uma survey encerrada");

        if (string.IsNullOrWhiteSpace(request.Description))
            throw new ArgumentException("A descrição da alternativa é obrigatória");

        alternative.Description = request.Description;

        _context.Alternatives.Update(alternative);
        await _context.SaveChangesAsync();

        return MapToDetailResponse(alternative);
    }

    public async Task<bool> DeleteAsync(Guid id)
    {
        var alternative = await _context.Alternatives
            .FirstOrDefaultAsync(a => a.Id == id);

        if (alternative == null)
            return false;

        var question = await _context.Questions.FindAsync(alternative.QuestionId);
        var survey = await _context.Surveys.FindAsync(question?.SurveyId);
        if (survey?.Status == SurveyStatus.Closed)
            throw new InvalidOperationException("Não é possível excluir alternativas de uma survey encerrada");

        var hasAnswers = await _context.Answers.AnyAsync(a => a.AlternativeId == id);
        if (hasAnswers)
            throw new InvalidOperationException("Não é possível excluir uma alternativa que já possui respostas");

        _context.Alternatives.Remove(alternative);
        await _context.SaveChangesAsync();

        return true;
    }

    private AlternativeDetailResponse MapToDetailResponse(Alternative alternative)
    {
        return new AlternativeDetailResponse
        {
            Id = alternative.Id,
            QuestionId = alternative.QuestionId,
            Description = alternative.Description
        };
    }
}