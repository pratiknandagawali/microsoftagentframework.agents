public class WorkflowEngine
{
    private readonly SupervisorAgent _supervisor;

    public WorkflowEngine(SupervisorAgent supervisor)
    {
        _supervisor = supervisor;
    }

    public async Task<string> RunAsync(string request)
    {
        return await _supervisor.HandleRequest(request);
    }
}