public class AppHost
{
    public IServiceProvider Services { get; }

    public AppHost(IServiceProvider services)
    {
        Services = services;
    }
}