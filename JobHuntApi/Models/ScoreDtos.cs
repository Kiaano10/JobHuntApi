namespace JobHuntApi.Models
{
    public class ScoreDtos
    {
        public record JobInput(string Title, string Company, string Location, string Snippet);
        public record ScoreResult(int Score, string Verdict, List<string> MatchedSkills, List<string> Reasons);
    }
}
