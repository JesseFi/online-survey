using OnlineSurvey.Domain.Entities;

namespace OnlineSurvey.Domain.Interfaces;

public interface ISurveyRepository
{
    // Consultas
    Task<Survey?> GetByIdAsync(Guid id);
    Task<Survey?> GetByIdWithQuestionsAsync(Guid id);
    Task<List<Survey>> GetAllAsync();
    Task<List<Survey>> GetActiveAsync();
    Task<bool> ExistsAsync(Guid id);

    // Comandos
    Task<Survey> AddAsync(Survey survey);
    Task UpdateAsync(Survey survey);
    Task DeleteAsync(Guid id);

    // Método auxiliar
    Task SaveChangesAsync();
}