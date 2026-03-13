public class LoggingMiddleware
{
    public async Task Invoke(string message, Func<Task> next)
    {
        Console.WriteLine($"Request: {message}");

        await next();

        Console.WriteLine("Completed");
    }
}