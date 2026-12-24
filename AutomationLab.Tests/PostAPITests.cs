using AutomationLab.Tests.Clients;
using AutomationLab.Tests.Helpers;
using AutomationLab.Tests.Models;
using NUnit.Framework;
using System.Net.Http;  
using System.Text.Json;

public class PostAPITests
{
    private PostsApiClient _httpPostClient;

    [OneTimeSetUp]
    public void SetUpHttpClient()
    {
        _httpPostClient = new PostsApiClient(TestConfig.ApiBaseUrl);
    }

    [OneTimeTearDown]
    public void TearDownHttpClient()
    {
        _httpPostClient.Dispose();
    }


    [Test]
    [Category("ResuableAPITests")]
    public async Task GetRequest()
    {
        ApiResponse<Post> PostApiResponse = await _httpPostClient.GetPostAsync(1);
        Assert.That(PostApiResponse.StatusCode, Is.EqualTo(System.Net.HttpStatusCode.OK));
    }
}