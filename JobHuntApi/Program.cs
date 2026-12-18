using JobHuntApi.Endpoints;
using JobHuntApi.Models;
using JobHuntApi.Services;

var builder = WebApplication.CreateBuilder(args);

_ = builder.Configuration["JobHuntApi:ApiKey"]
    ?? throw new InvalidOperationException("JobHuntApi:ApiKey is not configured.");

builder.Services.Configure<CandidateProfile>(builder.Configuration.GetSection("CandidateProfile"));
builder.Services.AddSingleton<JobScorer>();

var app = builder.Build();

app.MapGet("/", () => "JobHunt API is running");
app.MapScoreEndpoints();

app.Run();