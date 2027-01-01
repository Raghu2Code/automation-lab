using System.Net.Http.Headers;
using AutomationLab.Tests.Models;
using AutomationLab.Tests.Helpers;


namespace AutomationLab.Tests.Clients;

public class AuthClient : IDisposable
{

    private readonly HttpClient _httpClient;

    public AuthClient(string baseAddress, string? token = null)
    {
        _httpClient = new HttpClient();
        _httpClient.BaseAddress = new Uri(baseAddress);

        if (!string.IsNullOrWhiteSpace(token))
            _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
    }


    public void Dispose()
    {
        _httpClient.Dispose();
        GC.SuppressFinalize(this);
    }


    public async Task<ApiResponse<BearerResponse>> GetBearerAuthStatusAsync()
    {
        var response = await _httpClient.GetAsync("bearer");
        return await ApiResponseParser.ParseAsync<BearerResponse>(response);

    }


}