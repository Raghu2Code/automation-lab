using AutomationLab.Tests.Clients;
using AutomationLab.Tests.Helpers;
using AutomationLab.Tests.Models;


public class AuthApiTests
{
    private AuthClient _httpAuthClient = null!;

    [SetUp]
    public void SetUpHttpClient()
    {
        _httpAuthClient = new AuthClient(TestConfig.AuthBaseUrl, TestConfig.AuthToken);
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

        _httpAuthClient = new AuthClient(TestConfig.AuthBaseUrl);
        ApiResponse<BearerResponse> response = await _httpAuthClient.GetBearerAuthStatusAsync();
        Assert.That(response.StatusCode, Is.EqualTo(System.Net.HttpStatusCode.Unauthorized));
        Assert.That(response.Data, Is.Null);
    }


}