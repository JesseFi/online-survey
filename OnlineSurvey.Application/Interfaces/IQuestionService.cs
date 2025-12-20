using OnlineSurvey.Application.DTOs;

namespace OnlineSurvey.Application.Interfaces;

public interface IQuestionService
{
    Task<QuestionDetailResponse?> GetByIdAsync(Guid id);
    Task<QuestionDetailResponse?> GetByIdWithAlternativesAsync(Guid id);
    Task<List<QuestionDetailResponse>> GetBySurveyIdAsync(Guid surveyId);

    Task<QuestionDetailResponse> CreateAsync(Guid surveyId, QuestionRequest request);
    Task<QuestionDetailResponse> UpdateAsync(Guid id, QuestionRequest request);
    Task<bool> DeleteAsync(Guid id);
}