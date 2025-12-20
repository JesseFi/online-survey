namespace OnlineSurvey.Domain.Entities
{
    public class Answer : Entity
    {
        public Guid QuestionId { get; set; }
        public Guid? AlternativeId { get; set; }

        public DateTime? AnsweredAt { get; set; }

        public string? AnswerText { get; set; }
    }
}
