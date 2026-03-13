public class TheatreAgent
{
    private readonly TheatreTools _tools = new();

    public Task<string> FindTheatre(string movie)
    {
        return Task.FromResult(_tools.FindTheatre(movie));
    }
}