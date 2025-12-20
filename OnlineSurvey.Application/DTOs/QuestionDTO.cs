namespace OnlineSurvey.Application.DTOs;

public class QuestionRequest
{
    public string Statement { get; set; } = null!;
}

public class QuestionResponse
{
    public Guid Id { get; set; }
    public string Statement { get; set; } = null!;
    public List<AlternativeResponse> Alternatives { get; set; } = new();
}

public class QuestionDetailResponse
{
    public Guid Id { get; set; }
    public Guid SurveyId { get; set; }
    public string Statement { get; set; } = null!;
    public List<AlternativeResponse> Alternatives { get; set; } = new();
}