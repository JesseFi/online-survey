namespace OnlineSurvey.Application.DTOs;

public class AlternativeRequest
{
    public string Description { get; set; } = null!;
}

public class AlternativeResponse
{
    public Guid Id { get; set; }
    public string Description { get; set; } = null!;
}

public class AlternativeDetailResponse
{
    public Guid Id { get; set; }
    public Guid QuestionId { get; set; }
    public string Description { get; set; } = null!;
}