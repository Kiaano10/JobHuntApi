namespace JobHuntApi.Models
{
    public class CandidateProfile
    {
        public List<Skill> Skills { get; set; } = [];
        public List<string> JuniorSignals { get; set; } = [];
        public List<string> SeniorSignals { get; set; } = [];
        public List<string> PreferredLocations { get; set; } = [];
    }

    public class Skill 
    {
        public string Name { get; set; } = "";
        public int Weight { get; set; } = 1;
        public List<string> Aliases { get; set; } = [];

    }
}
