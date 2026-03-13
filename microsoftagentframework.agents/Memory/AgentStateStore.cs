public class AgentStateStore
{
    private readonly Dictionary<string, object> _state = new();

    public void Save(string key, object value)
    {
        _state[key] = value;
    }
}