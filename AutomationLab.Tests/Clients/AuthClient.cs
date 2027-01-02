using System.Net.Http.Headers;
using AutomationLab.Tests.Models;
using AutomationLab.Tests.Helpers;


namespace AutomationLab.Tests.Clients;

public class AuthClient : IDisposable
{

    private readonly HttpClient _httpClient;
    private readonly ITokenProvider? _tokenProvider;

    public AuthClient(string baseAddress, ITokenProvider? tokenProvider)
    {
        _httpClient = new HttpClient();
        _httpClient.BaseAddress = new Uri(baseAddress);
        _tokenProvider = tokenProvider;

    }

    public void Dispose()
    {
        _httpClient.Dispose();
        GC.SuppressFinalize(this);
    }


    public async Task<ApiResponse<BearerResponse>> GetBearerAuthStatusAsync()
    {
        var token = _tokenProvider is null ? string.Empty : await _tokenProvider.GetTokenAsync();
        using var request = new HttpRequestMessage(HttpMethod.Get, "bearer");

        if (!string.IsNullOrWhiteSpace(token))
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);

        var response = await _httpClient.SendAsync(request);
        return await ApiResponseParser.ParseAsync<BearerResponse>(response);

    }


}