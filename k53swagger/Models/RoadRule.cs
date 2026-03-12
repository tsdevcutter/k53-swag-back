namespace k53swagger.Models
{
    public class RoadRule
    {
        public int Id { get; set; }
        public string Text { get; set; } = string.Empty;
        public List<string> Options { get; set; } = new();
        public string CorrectAnswer { get; set; } = string.Empty;
    }

    public class RoadRulesRoot
    {
        public List<RoadRule> Questions { get; set; } = new();
    }
}
