public class MCPServer
{
    private readonly ToolRegistry _registry;

    public MCPServer(ToolRegistry registry)
    {
        _registry = registry;
    }

    public object Invoke(string tool)
    {
        return _registry.Get(tool);
    }
}