public class ObservabilityMiddleware
{
    public void Trace(string message)
    {
        Console.WriteLine($"TRACE: {message}");
    }
}