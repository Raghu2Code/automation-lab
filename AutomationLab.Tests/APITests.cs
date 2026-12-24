using AutomationLab.Tests.Helpers;
using AutomationLab.Tests.Models;
using NUnit.Framework;
using System.Net.Http;  
using System.Text.Json;

public class APITests
{
    private readonly HttpClient _httpClient;

    public APITests()
    {
        _httpClient = new HttpClient();
    }

    [OneTimeTearDown]
    public void DisposeHttpClient()
    {
        _httpClient.Dispose();
    }

    
    [Test]
    [Category("APITests")]
    public async Task PostRequest_ShouldReturnCreatedStatusCode()
    {
        // Arrange
        var requestUri = "https://jsonplaceholder.typicode.com/posts";
        
        var post = new Post
        {
            UserId = 1,
            Title = "Test Title",
            Body = "Test Body"
        };

        var content = new StringContent(JsonSerializer.Serialize(post, JsonDefaults.Options), System.Text.Encoding.UTF8, "application/json"); 

        // Act
        var response = await _httpClient.PostAsync(requestUri, content);

        // Assert
        Assert.That(response.StatusCode, Is.EqualTo(System.Net.HttpStatusCode.Created));
        var responsebody = await response.Content.ReadAsStringAsync();

        TestContext.Out.WriteLine(responsebody);

        var responsebodyObject = JsonSerializer.Deserialize<Post>(responsebody, JsonDefaults.Options);
        Assert.That(responsebodyObject, Is.Not.Null);
        Assert.That(responsebodyObject!.Id, Is.GreaterThan(0));
        Assert.That(responsebodyObject!.Body, Is.EqualTo(post.Body));
        Assert.That(responsebodyObject!.Title, Is.EqualTo(post.Title));
        Assert.That(responsebodyObject!.UserId, Is.EqualTo(post.UserId));
        
    }

    [Test]
    [Category("APITests")]
    public async Task GetRequest_ShouldReturnPost()
    {
        // Arrange
        var requestUri = "https://jsonplaceholder.typicode.com/posts/1";

        // Act
        var response = await _httpClient.GetAsync(requestUri);

        // Assert
        Assert.That(response.StatusCode, Is.EqualTo(System.Net.HttpStatusCode.OK));

        var responseBody = await response.Content.ReadAsStringAsync();
        TestContext.Out.WriteLine(responseBody);

        var post = JsonSerializer.Deserialize<Post>(responseBody, JsonDefaults.Options);
        Assert.That(post, Is.Not.Null);
        Assert.That(post!.Id, Is.EqualTo(1));
        Assert.That(post.UserId, Is.GreaterThan(0));
        Assert.That(post.Title, Is.Not.Empty);
        Assert.That(post.Body, Is.Not.Empty);
    }
}