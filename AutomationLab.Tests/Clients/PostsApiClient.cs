using System.Text.Json;
using AutomationLab.Tests.Helpers;
using AutomationLab.Tests.Models;
namespace AutomationLab.Tests.Clients;

public class PostsApiClient : IDisposable
{
    private readonly HttpClient _httpClient;

    public PostsApiClient(string baseAddress)
    {
        _httpClient = new HttpClient();
        _httpClient.BaseAddress = new Uri(baseAddress);
    }

    public void Dispose()
    {
        _httpClient.Dispose();
        GC.SuppressFinalize(this);
    }

    public async Task<ApiResponse<Post>> GetPostAsync(int id)
    {
        var response = await _httpClient.GetAsync($"posts/{id}");
        return await ApiResponseParser.ParseAsync<Post>(response);

    }

    public async Task<ApiResponse<Post>> CreatePostAsync(Post post)
    {

        var content = new StringContent(
            JsonSerializer.Serialize(post, JsonDefaults.Options),
            System.Text.Encoding.UTF8,
            "application/json");

        var response = await _httpClient.PostAsync("posts", content);
        return await ApiResponseParser.ParseAsync<Post>(response);
    }

}