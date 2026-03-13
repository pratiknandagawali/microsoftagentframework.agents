using microsoftagentframework.mcp.foundry.Services;

public class SeatAgent
{
    private readonly FoundryLLMService _llm;

    public SeatAgent(FoundryLLMService llm)
    {
        _llm = llm;
    }

    public async Task<string> ReserveSeat(string theatre)
    {
        var prompt = $"""
            You are a seat booking agent.

            Reserve the best available seat in this theatre.

            Theatre:
            {theatre}

            Return only the seat number.
            """;

        return await _llm.Ask(prompt);
    }
}