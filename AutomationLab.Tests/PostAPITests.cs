using AutomationLab.Tests.Clients;
using AutomationLab.Tests.Helpers;
using AutomationLab.Tests.Models;


public class PostAPITests
{
    private PostsApiClient _httpPostClient = null!;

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
    public async Task GetPost_ExistingId_ReturnsPost()
    {
        ApiResponse<Post> response = await _httpPostClient.GetPostAsync(1);
        Assert.That(response.StatusCode, Is.EqualTo(System.Net.HttpStatusCode.OK));
        Assert.That(response.Data, Is.Not.Null);
        Assert.Multiple(() =>
        {
            Assert.That(response.Data!.Title, Is.Not.Empty);
            Assert.That(response.Data.Body, Is.Not.Empty);
            Assert.That(response.Data.Id, Is.EqualTo(1));
        });

        await Assert.MultipleAsync(async () =>
            {
                Assert.That(response.Data!.Title, Is.Not.Empty);
                Assert.That(response.Data.Body, Is.Not.Empty);
                Assert.That(response.Data.Id, Is.EqualTo(1));
            });
    }

    [Test]
    [Category("ResuableAPITests")]
    public async Task CreatePost_ValidPost_ReturnsCreatedWithId()
    {
        var post = new Post
        {
            UserId = 3,
            Title = "Three Test Title",
            Body = "Three Test Body"
        };
        ApiResponse<Post> response = await _httpPostClient.CreatePostAsync(post);
        Assert.That(response.StatusCode, Is.EqualTo(System.Net.HttpStatusCode.Created));
        Assert.That(response.Data, Is.Not.Null);
        Assert.Multiple(() =>
        {
            Assert.That(response.Data!.Title, Is.EqualTo(post.Title));
            Assert.That(response.Data.Body, Is.EqualTo(post.Body));
            Assert.That(response.Data.Id, Is.GreaterThan(0));
            Assert.That(response.Data.UserId, Is.EqualTo(post.UserId));
        });
    }
}