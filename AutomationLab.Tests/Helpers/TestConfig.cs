using Microsoft.Extensions.Configuration;

namespace AutomationLab.Tests.Helpers;

public static class TestConfig
{
    private static readonly IConfiguration _configuration = new ConfigurationBuilder()
        .SetBasePath(AppContext.BaseDirectory)
        .AddJsonFile("appsettings.json", optional: false)
        .AddEnvironmentVariables()
        .Build();

    public static string ApiBaseUrl => GetRequired("Api:BaseUrl");
    public static string UiBaseUrl => GetRequired("Ui:BaseUrl");
    public static string AuthToken => GetRequired("Auth:Token");
    public static string AuthBaseUrl => GetRequired("Auth:baseUrl");

    private static string GetRequired(string key)
    {
        var value = _configuration[key];
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new InvalidOperationException($"Missing configuration value: {key}");
        }
        return value;
    }
}