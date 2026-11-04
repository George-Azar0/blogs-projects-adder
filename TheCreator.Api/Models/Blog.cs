namespace TheCreator.Api.Models;

// Represents a blog entity in the application.
// The Blog class defines the properties of a blog, including its Id, Title, Description, and Date. It is used to store and retrieve blog data from the database.
public class Blog
{
    public int Id { get; set; }
    public required string Title { get; set; } 
    public required string Description { get; set; } 
    public required DateOnly Date { get; set; }


}
