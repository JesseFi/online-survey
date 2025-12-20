using Microsoft.EntityFrameworkCore;
using OnlineSurvey.Application.DTOs;
using OnlineSurvey.Application.Interfaces;
using OnlineSurvey.Data;
using OnlineSurvey.Domain.Entities;
using OnlineSurvey.Domain.Enums;

namespace OnlineSurvey.Application.Services;

public class QuestionService : IQuestionService
{
    private readonly AppDbContext _context;

    public QuestionService(AppDbContext context)
    {
        _context = context;
    }
    public async Task<QuestionDetailResponse?> GetByIdAsync(Guid id)
    {
        var question = await _context.Questions
            .Include(q => q.Alternatives)
            .FirstOrDefaultAsync(q => q.Id == id);

        return question == null ? null : MapToDetailResponse(question);
    }

    public async Task<QuestionDetailResponse?> GetByIdWithAlternativesAsync(Guid id)
    {
        return await GetByIdAsync(id);
    }

    public async Task<List<QuestionDetailResponse>> GetBySurveyIdAsync(Guid surveyId)
    {
        var questions = await _context.Questions
            .Include(q => q.Alternatives)
            .Where(q => q.SurveyId == surveyId)
            .ToListAsync();

        return questions.Select(MapToDetailResponse).ToList();
    }
    public async Task<QuestionDetailResponse> CreateAsync(Guid surveyId, QuestionRequest request)
    {
        var surveyExists = await _context.Surveys.AnyAsync(s => s.Id == surveyId);
        if (!surveyExists)
            throw new KeyNotFoundException($"Survey com ID {surveyId} não encontrada");

        var survey = await _context.Surveys.FindAsync(surveyId);
        if (survey?.Status == SurveyStatus.Closed)
            throw new InvalidOperationException("Não é possível adicionar perguntas a uma survey encerrada");

        if (string.IsNullOrWhiteSpace(request.Statement))
            throw new ArgumentException("O enunciado da pergunta é obrigatório");

        var question = new Question
        {
            Id = Guid.NewGuid(),
            SurveyId = surveyId,
            Statement = request.Statement
        };

        await _context.Questions.AddAsync(question);
        await _context.SaveChangesAsync();

        return MapToDetailResponse(question);
    }

    public async Task<QuestionDetailResponse> UpdateAsync(Guid id, QuestionRequest request)
    {
        var question = await _context.Questions
            .Include(q => q.Alternatives)
            .FirstOrDefaultAsync(q => q.Id == id);

        if (question == null)
            throw new KeyNotFoundException($"Pergunta com ID {id} não encontrada");

        var survey = await _context.Surveys.FindAsync(question.SurveyId);
        if (survey?.Status == SurveyStatus.Closed)
            throw new InvalidOperationException("Não é possível editar perguntas de uma survey encerrada");

        if (string.IsNullOrWhiteSpace(request.Statement))
            throw new ArgumentException("O enunciado da pergunta é obrigatório");

        question.Statement = request.Statement;

        _context.Questions.Update(question);
        await _context.SaveChangesAsync();

        return MapToDetailResponse(question);
    }

    public async Task<bool> DeleteAsync(Guid id)
    {
        var question = await _context.Questions
            .FirstOrDefaultAsync(q => q.Id == id);

        if (question == null)
            return false;

        var survey = await _context.Surveys.FindAsync(question.SurveyId);
        if (survey?.Status == SurveyStatus.Closed)
            throw new InvalidOperationException("Não é possível excluir perguntas de uma survey encerrada");

        _context.Questions.Remove(question);
        await _context.SaveChangesAsync();

        return true;
    }

    private QuestionDetailResponse MapToDetailResponse(Question question)
    {
        return new QuestionDetailResponse
        {
            Id = question.Id,
            SurveyId = question.SurveyId,
            Statement = question.Statement,
            Alternatives = question.Alternatives.Select(a => new AlternativeResponse
            {
                Id = a.Id,
                Description = a.Description
            }).ToList()
        };
    }
}