using Microsoft.EntityFrameworkCore;
using OnlineSurvey.Domain.Entities;
using OnlineSurvey.Domain.Interfaces;

namespace OnlineSurvey.Data.Repositories;

public class QuestionRepository : IQuestionRepository
{
    private readonly AppDbContext _context;

    public QuestionRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<Question?> GetByIdAsync(Guid id)
    {
        return await _context.Questions
            .FirstOrDefaultAsync(q => q.Id == id);
    }

    public async Task<Question?> GetByIdWithAlternativesAsync(Guid id)
    {
        return await _context.Questions
            .Include(q => q.Alternatives)
            .FirstOrDefaultAsync(q => q.Id == id);
    }

    public async Task<List<Question>> GetBySurveyIdAsync(Guid surveyId)
    {
        return await _context.Questions
            .Include(q => q.Alternatives)
            .Where(q => q.SurveyId == surveyId)
            .ToListAsync();
    }

    public async Task<bool> ExistsAsync(Guid id)
    {
        return await _context.Questions.AnyAsync(q => q.Id == id);
    }

    public async Task<Question> AddAsync(Question question)
    {
        await _context.Questions.AddAsync(question);
        await SaveChangesAsync();
        return question;
    }

    public async Task UpdateAsync(Question question)
    {
        _context.Questions.Update(question);
        await SaveChangesAsync();
    }

    public async Task DeleteAsync(Guid id)
    {
        var question = await GetByIdAsync(id);
        if (question != null)
        {
            _context.Questions.Remove(question);
            await SaveChangesAsync();
        }
    }

    public async Task SaveChangesAsync()
    {
        await _context.SaveChangesAsync();
    }
}