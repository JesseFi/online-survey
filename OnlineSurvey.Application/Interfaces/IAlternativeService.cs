using OnlineSurvey.Application.DTOs;

namespace OnlineSurvey.Application.Interfaces;

public interface IAlternativeService
{
    Task<AlternativeDetailResponse?> GetByIdAsync(Guid id);
    Task<List<AlternativeDetailResponse>> GetByQuestionIdAsync(Guid questionId);

    Task<AlternativeDetailResponse> CreateAsync(Guid questionId, AlternativeRequest request);
    Task<AlternativeDetailResponse> UpdateAsync(Guid id, AlternativeRequest request);
    Task<bool> DeleteAsync(Guid id);
}