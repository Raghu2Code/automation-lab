using System.Text.Json;

namespace AutomationLab.Tests.Helpers;

public static class JsonDefaults
{
    public static readonly JsonSerializerOptions Options = new JsonSerializerOptions(JsonSerializerDefaults.Web)
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase
    };  
}