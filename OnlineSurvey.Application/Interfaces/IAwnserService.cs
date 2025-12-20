using OnlineSurvey.Application.DTOs;

namespace OnlineSurvey.Application.Interfaces;

public interface IAnswerService
{
    Task<AnswerResponse?> GetByIdAsync(Guid id);
    Task<List<AnswerResponse>> GetByQuestionIdAsync(Guid questionId);
    Task<List<AnswerResponse>> GetByAlternativeIdAsync(Guid alternativeId);

    Task<AnswerResponse> CreateAsync(AnswerRequest request);
    Task<bool> DeleteAsync(Guid id);
}