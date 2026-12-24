namespace AutomationLab.Tests.Models;

public class Post
{
    public int UserId { get; set; }
    
    public int Id { get; set; }

    public required string Title { get; set; }

    public required string Body { get; set; }
}