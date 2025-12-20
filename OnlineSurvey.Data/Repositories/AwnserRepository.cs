using Microsoft.EntityFrameworkCore;
using OnlineSurvey.Domain.Entities;
using OnlineSurvey.Domain.Interfaces;

namespace OnlineSurvey.Data.Repositories;

public class AnswerRepository : IAnswerRepository
{
    private readonly AppDbContext _context;

    public AnswerRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<Answer?> GetByIdAsync(Guid id)
    {
        return await _context.Answers
            .FirstOrDefaultAsync(a => a.Id == id);
    }

    public async Task<List<Answer>> GetByQuestionIdAsync(Guid questionId)
    {
        return await _context.Answers
            .Where(a => a.QuestionId == questionId)
            .OrderByDescending(a => a.AnsweredAt)
            .ToListAsync();
    }

    public async Task<List<Answer>> GetByAlternativeIdAsync(Guid alternativeId)
    {
        return await _context.Answers
            .Where(a => a.AlternativeId == alternativeId)
            .OrderByDescending(a => a.AnsweredAt)
            .ToListAsync();
    }

    public async Task<int> CountByQuestionIdAsync(Guid questionId)
    {
        return await _context.Answers
            .CountAsync(a => a.QuestionId == questionId);
    }

    public async Task<int> CountByAlternativeIdAsync(Guid alternativeId)
    {
        return await _context.Answers
            .CountAsync(a => a.AlternativeId == alternativeId);
    }

    public async Task<Dictionary<Guid, int>> GetAnswerCountsByAlternativesAsync(Guid questionId)
    {
        return await _context.Answers
            .Where(a => a.QuestionId == questionId && a.AlternativeId != null)
            .GroupBy(a => a.AlternativeId!.Value)
            .Select(g => new { AlternativeId = g.Key, Count = g.Count() })
            .ToDictionaryAsync(x => x.AlternativeId, x => x.Count);
    }

    public async Task<Answer> AddAsync(Answer answer)
    {
        // Define a data/hora da resposta se não foi informada
        if (!answer.AnsweredAt.HasValue)
        {
            answer.AnsweredAt = DateTime.UtcNow;
        }

        await _context.Answers.AddAsync(answer);
        await SaveChangesAsync();
        return answer;
    }

    public async Task UpdateAsync(Answer answer)
    {
        _context.Answers.Update(answer);
        await SaveChangesAsync();
    }

    public async Task DeleteAsync(Guid id)
    {
        var answer = await GetByIdAsync(id);
        if (answer != null)
        {
            _context.Answers.Remove(answer);
            await SaveChangesAsync();
        }
    }

    public async Task SaveChangesAsync()
    {
        await _context.SaveChangesAsync();
    }
}