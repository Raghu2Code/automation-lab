
using System.Text.Json;
using AutomationLab.Tests.Models;
using AutomationLab.Tests.Helpers;

namespace AutomationLab.Tests.Helpers;

public static class ApiResponseParser
{
    public static async Task<ApiResponse<T>> ParseAsync<T>(HttpResponseMessage response)
    {
        var rawBody = await response.Content.ReadAsStringAsync();
        T? responseObject = default;

        try
        {
            responseObject = JsonSerializer.Deserialize<T>(rawBody, JsonDefaults.Options)
                ?? throw new JsonException("Response body deserialized to null.");
        }
        catch (JsonException)
        {
            //Data stays null; the caller checks StatusCode and RawBody
        }

        return new ApiResponse<T>
        {
            StatusCode = response.StatusCode,
            Data = responseObject,
            RawBody = rawBody
        };
    }
}