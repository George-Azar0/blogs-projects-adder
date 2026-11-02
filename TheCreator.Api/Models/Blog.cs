namespace TheCreator.Api.Models;

// Represents a blog entity in the application.
public class Blog
{
    public int Id { get; set; }
    public required string Title { get; set; } 
    public required string Description { get; set; } 
    public required DateOnly Date { get; set; }
}