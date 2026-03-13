using microsoftagentframework.mcp.foundry.Services;

public class MovieAgent
{
    private readonly FoundryLLMService _llm;

    public MovieAgent(FoundryLLMService llm)
    {
        _llm = llm;
    }

    public async Task<string> FindMovie(string request)
    {
        var prompt = $"""
            You are a movie selection agent.

            Extract the movie name from the user request.

            User Request:
            {request}

            Only return the movie name.
            """;

        return await _llm.Ask(prompt);
    }
}