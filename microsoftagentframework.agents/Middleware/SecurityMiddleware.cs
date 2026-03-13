public class SecurityMiddleware
{
    public bool Validate(string token)
    {
        return token == "valid";
    }
}