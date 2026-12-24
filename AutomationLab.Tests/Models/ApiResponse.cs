using System.Net;
namespace AutomationLab.Tests.Models;
public class ApiResponse<T>
{
    public HttpStatusCode StatusCode {get; set;}
    public T? Data {get; set;}
    public string? RawBody {get; set;}
}