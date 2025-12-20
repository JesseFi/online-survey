using Microsoft.EntityFrameworkCore;
using OnlineSurvey.Domain.Entities;
using OnlineSurvey.Domain.Enums;
using OnlineSurvey.Domain.Interfaces;

namespace OnlineSurvey.Data.Repositories;

public class SurveyRepository : ISurveyRepository
{
    private readonly AppDbContext _context;

    public SurveyRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<Survey?> GetByIdAsync(Guid id)
    {
        return await _context.Surveys
            .FirstOrDefaultAsync(s => s.Id == id);
    }

    public async Task<Survey?> GetByIdWithQuestionsAsync(Guid id)
    {
        return await _context.Surveys
            .Include(s => s.Questions)
                .ThenInclude(q => q.Alternatives)
            .FirstOrDefaultAsync(s => s.Id == id);
    }

    public async Task<List<Survey>> GetAllAsync()
    {
        return await _context.Surveys
            .OrderByDescending(s => s.CreatedAt)
            .ToListAsync();
    }

    public async Task<List<Survey>> GetActiveAsync()
    {
        return await _context.Surveys
            .Where(s => s.Status == SurveyStatus.Published)
            .OrderByDescending(s => s.CreatedAt)
            .ToListAsync();
    }

    public async Task<bool> ExistsAsync(Guid id)
    {
        return await _context.Surveys.AnyAsync(s => s.Id == id);
    }

    public async Task<Survey> AddAsync(Survey survey)
    {
        await _context.Surveys.AddAsync(survey);
        await SaveChangesAsync();
        return survey;
    }

    public async Task UpdateAsync(Survey survey)
    {
        _context.Surveys.Update(survey);
        await SaveChangesAsync();
    }

    public async Task DeleteAsync(Guid id)
    {
        var survey = await GetByIdAsync(id);
        if (survey != null)
        {
            _context.Surveys.Remove(survey);
            await SaveChangesAsync();
        }
    }

    public async Task SaveChangesAsync()
    {
        await _context.SaveChangesAsync();
    }
}