public class ConversationMemory
{
    public List<string> Messages { get; } = new();

    public void Add(string message)
    {
        Messages.Add(message);
    }
}