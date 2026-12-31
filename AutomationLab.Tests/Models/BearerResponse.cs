namespace AutomationLab.Tests.Models;

public class BearerResponse
{

    public bool Authenticated { get; set; }

    public required string Token { get; set; }

}