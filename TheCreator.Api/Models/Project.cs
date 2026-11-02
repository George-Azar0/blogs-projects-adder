namespace TheCreator.Api.Models;

// Represents a Project entity in the application.
public class Project
{
    public int Id { get; set; }
    public required string Title { get; set; } 
    public LangType? LangType { get; set; } 
    public int LangTypeID { get; set; }
    public required string Description { get; set; }
    public required string Image { get; set; }
    public required string GitHubUrl { get; set; }
    public required DateOnly Date { get; set; }
}