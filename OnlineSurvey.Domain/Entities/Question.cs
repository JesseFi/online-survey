namespace OnlineSurvey.Domain.Entities

{
    public class Question : Entity
    {
        public Guid SurveyId { get; set; }
        public string Statement { get; set; } = null!;

        public List<Alternative> Alternatives { get; set; } = new();

    }
}
