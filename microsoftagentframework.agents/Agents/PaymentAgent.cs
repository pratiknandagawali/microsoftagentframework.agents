using microsoftagentframework.mcp.foundry.Services;

public class PaymentAgent
{
    private readonly FoundryLLMService _llm;

    public PaymentAgent(FoundryLLMService llm)
    {
        _llm = llm;
    }

    public async Task<string> ProcessPayment(string seat)
    {
        var prompt = $"""
            You are a payment processing agent.

            Confirm payment for the seat below.

            Seat:
            {seat}

            Return a confirmation message.
            """;

        return await _llm.Ask(prompt);
    }
}