using OnlineSurvey.Domain.Entities;

namespace OnlineSurvey.Domain.Entities;

public class Alternative : Entity
{
    public Guid QuestionId { get; set; }

    public string Description { get; set; } = null!;
}
