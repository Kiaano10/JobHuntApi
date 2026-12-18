using JobHuntApi.Models;
using JobHuntApi.Security;
using JobHuntApi.Services;
using System.Runtime.CompilerServices;
using static JobHuntApi.Models.ScoreDtos;

namespace JobHuntApi.Endpoints
{
    public static class ScoreEndpoints
    {
        public static void MapScoreEndpoints(this IEndpointRouteBuilder app)
        {
            var group = app.MapGroup("/api/jobs").AddEndpointFilter<ApiKeyFilter>();

            group.MapPost("/score", (JobInput job, JobScorer scorer) =>
            string.IsNullOrWhiteSpace(job.Title)
            ? Results.BadRequest(new { error = "Title is required" })
            : Results.Ok(scorer.Score(job)));
        }
    }
}
