using OnlineSurvey.Domain.Enums;

namespace OnlineSurvey.Application.DTOs;

public class SurveyRequest
{
    public string Title { get; set; } = null!;
    public string? Description { get; set; }
}

public class SurveyResponse
{
    public Guid Id { get; set; }
    public string Title { get; set; } = null!;
    public string? Description { get; set; }
    public SurveyStatus Status { get; set; }
    public string StatusDescription => Status.ToString();
    public DateTime CreatedAt { get; set; }
    public DateTime? ClosedAt { get; set; }
}

public class SurveyDetailResponse
{
    public Guid Id { get; set; }
    public string Title { get; set; } = null!;
    public string? Description { get; set; }
    public SurveyStatus Status { get; set; }
    public string StatusDescription => Status.ToString();
    public DateTime CreatedAt { get; set; }
    public DateTime? ClosedAt { get; set; }
    public List<QuestionResponse> Questions { get; set; } = new();
}