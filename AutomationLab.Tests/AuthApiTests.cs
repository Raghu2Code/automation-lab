using AutomationLab.Tests.Clients;
using AutomationLab.Tests.Helpers;
using AutomationLab.Tests.Models;


public class AuthApiTests
{
    private AuthClient _httpAuthClient = null!;
    private ITokenProvider _tokenProvider = null!;

    [SetUp]
    public void SetUpHttpClient()
    {
        if (TestConfig.AuthMode.Equals("fixed", StringComparison.OrdinalIgnoreCase))
        {
            _tokenProvider = new FixedTokenProvider(TestConfig.AuthToken);
        }
        else if (TestConfig.AuthMode.Equals("login", StringComparison.OrdinalIgnoreCase))
        {
            _tokenProvider = new LoginTokenProvider(TestConfig.AuthUserName, TestConfig.AuthPassword);
        }
        else
        {
            throw new InvalidOperationException($"Auth mode '{TestConfig.AuthMode}' is not implemented.");
        }

        _httpAuthClient = new AuthClient(TestConfig.AuthBaseUrl, _tokenProvider);
    }

    [TearDown]
    public void TearDownHttpClient()
    {
        _httpAuthClient.Dispose();
    }


    [Test]
    [Category("AuthAPITests")]
    public async Task GetBearerToken()
    {
        ApiResponse<BearerResponse> response = await _httpAuthClient.GetBearerAuthStatusAsync();
        Assert.That(response.StatusCode, Is.EqualTo(System.Net.HttpStatusCode.OK));
        Assert.That(response.Data, Is.Not.Null);
        Assert.Multiple(() =>
        {
            Assert.That(response.Data!.Authenticated, Is.True);
            Assert.That(response.Data!.Token.Equals(TestConfig.AuthToken));

        });
    }

    [Test]
    [Category("AuthAPITests")]
    public async Task NegativeGetBearerToken()
    {
        using var noTokenClient = new AuthClient(TestConfig.AuthBaseUrl, new FixedTokenProvider(" "));

        ApiResponse<BearerResponse> response = await noTokenClient.GetBearerAuthStatusAsync();

        Assert.That(response.StatusCode, Is.EqualTo(System.Net.HttpStatusCode.Unauthorized));
        Assert.That(response.Data, Is.Null);
    }


}