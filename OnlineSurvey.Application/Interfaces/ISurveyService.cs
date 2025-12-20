using OnlineSurvey.Application.DTOs;

namespace OnlineSurvey.Application.Interfaces;

public interface ISurveyService
{
    Task<SurveyResponse?> GetByIdAsync(Guid id);
    Task<SurveyDetailResponse?> GetByIdWithDetailsAsync(Guid id);
    Task<List<SurveyResponse>> GetAllAsync();
    Task<List<SurveyResponse>> GetActiveAsync();
    Task<SurveyResponse> CreateAsync(SurveyRequest request);
    Task<SurveyResponse> UpdateAsync(Guid id, SurveyRequest request);
    Task<bool> DeleteAsync(Guid id);
    Task<SurveyResponse> PublishAsync(Guid id);
    Task<SurveyResponse> CloseAsync(Guid id);
}