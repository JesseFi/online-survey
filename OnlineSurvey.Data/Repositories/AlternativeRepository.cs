using Microsoft.EntityFrameworkCore;
using OnlineSurvey.Domain.Entities;
using OnlineSurvey.Domain.Interfaces;

namespace OnlineSurvey.Data.Repositories;

public class AlternativeRepository : IAlternativeRepository
{
    private readonly AppDbContext _context;

    public AlternativeRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<Alternative?> GetByIdAsync(Guid id)
    {
        return await _context.Alternatives
            .FirstOrDefaultAsync(a => a.Id == id);
    }

    public async Task<List<Alternative>> GetByQuestionIdAsync(Guid questionId)
    {
        return await _context.Alternatives
            .Where(a => a.QuestionId == questionId)
            .ToListAsync();
    }

    public async Task<bool> ExistsAsync(Guid id)
    {
        return await _context.Alternatives.AnyAsync(a => a.Id == id);
    }

    public async Task<Alternative> AddAsync(Alternative alternative)
    {
        await _context.Alternatives.AddAsync(alternative);
        await SaveChangesAsync();
        return alternative;
    }

    public async Task UpdateAsync(Alternative alternative)
    {
        _context.Alternatives.Update(alternative);
        await SaveChangesAsync();
    }

    public async Task DeleteAsync(Guid id)
    {
        var alternative = await GetByIdAsync(id);
        if (alternative != null)
        {
            _context.Alternatives.Remove(alternative);
            await SaveChangesAsync();
        }
    }

    public async Task SaveChangesAsync()
    {
        await _context.SaveChangesAsync();
    }
}