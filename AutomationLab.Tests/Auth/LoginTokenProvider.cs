public class LoginTokenProvider : ITokenProvider
{
    private readonly string _token;

    public LoginTokenProvider(string username, string password)
    {
        // Simulate login and token retrieval
        _token = $"{username}:{password}";
    }

    public async Task<string> GetTokenAsync()
    {
        return await Task.FromResult(_token);
    }
}