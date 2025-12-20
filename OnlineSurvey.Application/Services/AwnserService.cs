using Microsoft.EntityFrameworkCore;
using OnlineSurvey.Application.DTOs;
using OnlineSurvey.Application.Interfaces;
using OnlineSurvey.Data;
using OnlineSurvey.Domain.Entities;
using OnlineSurvey.Domain.Enums;

namespace OnlineSurvey.Application.Services;

public class AnswerService : IAnswerService
{
    private readonly AppDbContext _context;

    public AnswerService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<AnswerResponse?> GetByIdAsync(Guid id)
    {
        var answer = await _context.Answers
            .FirstOrDefaultAsync(a => a.Id == id);

        return answer == null ? null : MapToResponse(answer);
    }

    public async Task<List<AnswerResponse>> GetByQuestionIdAsync(Guid questionId)
    {
        var answers = await _context.Answers
            .Where(a => a.QuestionId == questionId)
            .OrderByDescending(a => a.AnsweredAt)
            .ToListAsync();

        return answers.Select(MapToResponse).ToList();
    }

    public async Task<List<AnswerResponse>> GetByAlternativeIdAsync(Guid alternativeId)
    {
        var answers = await _context.Answers
            .Where(a => a.AlternativeId == alternativeId)
            .OrderByDescending(a => a.AnsweredAt)
            .ToListAsync();

        return answers.Select(MapToResponse).ToList();
    }

    public async Task<AnswerResponse> CreateAsync(AnswerRequest request)
    {
        var question = await _context.Questions
            .Include(q => q.Alternatives)
            .FirstOrDefaultAsync(q => q.Id == request.QuestionId);

        if (question == null)
            throw new KeyNotFoundException($"Pergunta com ID {request.QuestionId} não encontrada");

        var survey = await _context.Surveys.FindAsync(question.SurveyId);
        if (survey?.Status != SurveyStatus.Published)
            throw new InvalidOperationException("Só é possível responder surveys que estão ativas");

        if (request.AlternativeId.HasValue)
        {
            var alternativeExists = question.Alternatives.Any(a => a.Id == request.AlternativeId.Value);
            if (!alternativeExists)
                throw new ArgumentException($"Alternativa com ID {request.AlternativeId} não pertence a esta pergunta");
        }

        if (!request.AlternativeId.HasValue && string.IsNullOrWhiteSpace(request.AnswerText))
            throw new ArgumentException("É necessário informar uma alternativa ou um texto de resposta");

        var answer = new Answer
        {
            Id = Guid.NewGuid(),
            QuestionId = request.QuestionId,
            AlternativeId = request.AlternativeId,
            AnswerText = request.AnswerText,
            AnsweredAt = DateTime.UtcNow
        };

        await _context.Answers.AddAsync(answer);
        await _context.SaveChangesAsync();

        return MapToResponse(answer);
    }

    public async Task<bool> DeleteAsync(Guid id)
    {
        var answer = await _context.Answers
            .FirstOrDefaultAsync(a => a.Id == id);

        if (answer == null)
            return false;

        _context.Answers.Remove(answer);
        await _context.SaveChangesAsync();

        return true;
    }

    private AnswerResponse MapToResponse(Answer answer)
    {
        return new AnswerResponse
        {
            Id = answer.Id,
            QuestionId = answer.QuestionId,
            AlternativeId = answer.AlternativeId,
            AnsweredAt = answer.AnsweredAt,
            AnswerText = answer.AnswerText
        };
    }
}