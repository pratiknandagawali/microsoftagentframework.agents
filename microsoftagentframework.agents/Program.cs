using Microsoft.Extensions.AI;
using microsoftagentframework.mcp.foundry.Services;
using OpenAI;
using OpenAI.Responses;
using System.ClientModel;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddScoped<PlannerAgent>();
builder.Services.AddScoped<SupervisorAgent>();
builder.Services.AddHttpClient<FoundryLLMService>();
builder.Services.AddScoped<MovieAgent>();
builder.Services.AddScoped<TheatreAgent>();
builder.Services.AddScoped<SeatAgent>();
builder.Services.AddScoped<PaymentAgent>();

builder.Services.AddSingleton<ToolRegistry>();

builder.Services.AddSingleton<ConversationMemory>();
builder.Services.AddSingleton<VectorMemory>();

builder.Services.AddScoped<WorkflowEngine>();

var app = builder.Build();

app.MapGet("/", () => "Movie Booking Agent Running");

app.MapGet("/chat", async (WorkflowEngine engine) =>
{
    return await engine.RunAsync("Book 2 tickets for Interstellar in Nagpur tonight");
});

app.Run();