public class FixedTokenProvider : ITokenProvider
{
    private readonly string _token;

    public FixedTokenProvider(string token)
    {
        _token = token;
    }

    public Task<string> GetTokenAsync()
    {
        return Task.FromResult(_token);
    }
}