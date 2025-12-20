using OnlineSurvey.Domain.Entities;

namespace OnlineSurvey.Domain.Interfaces;

public interface IQuestionRepository
{
    // Consultas
    Task<Question?> GetByIdAsync(Guid id);
    Task<Question?> GetByIdWithAlternativesAsync(Guid id);
    Task<List<Question>> GetBySurveyIdAsync(Guid surveyId);
    Task<bool> ExistsAsync(Guid id);

    // Comandos
    Task<Question> AddAsync(Question question);
    Task UpdateAsync(Question question);
    Task DeleteAsync(Guid id);

    // Método auxiliar
    Task SaveChangesAsync();
}