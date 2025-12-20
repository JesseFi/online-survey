using OnlineSurvey.Domain.Enums;

namespace OnlineSurvey.Domain.Entities
{
    public class Survey : Entity
    {
        public string Title { get; set; } = null!;
        public string? Description { get; set; }

        public SurveyStatus Status { get; set; }

        public DateTime CreatedAt { get; set; }

        public DateTime? ClosedAt { get; set; }

        public List<Question> Questions { get; set; } = new();

    }
}
