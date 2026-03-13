using microsoftagentframework.mcp.foundry.Services;

public class PlannerAgent
{
    private readonly FoundryLLMService _llm;

    public PlannerAgent(FoundryLLMService llm)
    {
        _llm = llm;
    }

    public async Task<string> CreatePlanAsync(string request)
    {
        var prompt = $"""
        You are a planner agent for movie booking.

        User request:
        {request}

        Break this into steps.
        """;

        return await _llm.Ask(prompt);
    }
}