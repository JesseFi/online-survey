using OnlineSurvey.Domain.Entities;

namespace OnlineSurvey.Domain.Interfaces;

public interface IAnswerRepository
{
    // Consultas
    Task<Answer?> GetByIdAsync(Guid id);
    Task<List<Answer>> GetByQuestionIdAsync(Guid questionId);
    Task<List<Answer>> GetByAlternativeIdAsync(Guid alternativeId);
    Task<int> CountByQuestionIdAsync(Guid questionId);
    Task<int> CountByAlternativeIdAsync(Guid alternativeId);

    // Comandos
    Task<Answer> AddAsync(Answer answer);
    Task UpdateAsync(Answer answer);
    Task DeleteAsync(Guid id);

    // Métodos especiais para relatórios
    Task<Dictionary<Guid, int>> GetAnswerCountsByAlternativesAsync(Guid questionId);

    // Método auxiliar
    Task SaveChangesAsync();
}