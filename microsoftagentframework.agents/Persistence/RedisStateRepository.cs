public class RedisStateRepository
{
    public void Save(string key, string value)
    {
        Console.WriteLine($"Redis saved {key}");
    }
}