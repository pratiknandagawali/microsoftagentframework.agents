public class ToolRegistry
{
    private readonly Dictionary<string, object> _tools = new();

    public void Register(string name, object tool)
    {
        _tools[name] = tool;
    }

    public object Get(string name)
    {
        return _tools[name];
    }
}