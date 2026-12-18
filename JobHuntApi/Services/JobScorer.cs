using JobHuntApi.Models;
using Microsoft.Extensions.Options;
using System.Text.RegularExpressions;
using static JobHuntApi.Models.ScoreDtos;

namespace JobHuntApi.Services;

public class JobScorer(IOptions<CandidateProfile> options)
{
    private readonly CandidateProfile _profile = options.Value;

    public ScoreResult Score(JobInput job)
    {
        var text = $"{job.Title} {job.Snippet}".ToLowerInvariant();
        var location = (job.Location ?? "").ToLowerInvariant();
        var reasons = new List<string>();
        var score = 40;

        //skills
        var matched = _profile.Skills
            .Where(s => s.Aliases.Any(a => ContainsTerm(text, a)))
            .ToList();
        var SkillPoints = Math.Min(40, matched.Sum(s => s.Weight * 5));
        score += SkillPoints;
        if (matched.Count > 0)
            reasons.Add($"Matched skills : {string.Join(",", matched.Select(s => s.Name))} (+{SkillPoints})");

        //senior
        if (_profile.SeniorSignals.Any(s => ContainsTerm(text, s)))
        {
            score -= 40;
            reasons.Add("Looks senior-level (-40)");
        }
        else if (_profile.JuniorSignals.Any(s => ContainsTerm(text, s)))
        {
            score += 15;
            reasons.Add("Junior / graduate role (+15)");
        }

        //location
        if (_profile.PreferredLocations.Any(l => location.Contains(l.ToLowerInvariant()) || ContainsTerm(text, l)))
        {
            score += 10;
            reasons.Add("Preferred location or remote (+10)");
        }

        score = Math.Clamp(score, 0, 100);
        var verdict = score >= 70 ? "strong" : score >= 50 ? "possible" : "skip";

        return new ScoreResult(score, verdict, matched.Select(score => score.Name).ToList(), reasons);

  
    }

    // Whole-term match: "api" matches "REST API" but not "rapid"
    private static bool ContainsTerm(string text, string term) =>
     Regex.IsMatch(text, $@"(?<![a-z0-9]){Regex.Escape(term.ToLowerInvariant())}(?![a-z0-9])");
}