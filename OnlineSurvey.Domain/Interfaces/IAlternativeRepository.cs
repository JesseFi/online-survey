using OnlineSurvey.Domain.Entities;

namespace OnlineSurvey.Domain.Interfaces;

public interface IAlternativeRepository
{
    // Consultas
    Task<Alternative?> GetByIdAsync(Guid id);
    Task<List<Alternative>> GetByQuestionIdAsync(Guid questionId);
    Task<bool> ExistsAsync(Guid id);

    // Comandos
    Task<Alternative> AddAsync(Alternative alternative);
    Task UpdateAsync(Alternative alternative);
    Task DeleteAsync(Guid id);

    // Método auxiliar
    Task SaveChangesAsync();
}