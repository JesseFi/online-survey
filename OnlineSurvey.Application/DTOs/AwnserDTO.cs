namespace OnlineSurvey.Application.DTOs;

public class AnswerRequest
{
    public Guid QuestionId { get; set; }
    public Guid? AlternativeId { get; set; }
    public string? AnswerText { get; set; }
}

public class AnswerResponse
{
    public Guid Id { get; set; }
    public Guid QuestionId { get; set; }
    public Guid? AlternativeId { get; set; }
    public DateTime? AnsweredAt { get; set; }
    public string? AnswerText { get; set; }
}

public class AnswerDetailResponse
{
    public Guid Id { get; set; }
    public Guid QuestionId { get; set; }
    public string QuestionStatement { get; set; } = null!;
    public Guid? AlternativeId { get; set; }
    public string? AlternativeDescription { get; set; }
    public DateTime? AnsweredAt { get; set; }
    public string? AnswerText { get; set; }
}