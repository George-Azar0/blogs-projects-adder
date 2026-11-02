namespace TheCreator.Api.Dtos;

// Represents the data transfer object for a blog.
public record BlogDto(

    int Id,
    string Description,
    string Title,
    DateOnly Date
);