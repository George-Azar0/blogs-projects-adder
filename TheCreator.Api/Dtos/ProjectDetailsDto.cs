namespace TheCreator.Api.Dtos;

// Represents the data transfer object for a project.
public record ProjectDetailsDto(

    int Id,
    string Description,
    string Title,
    int LangTypeID,
    string Image,
    string GitHubUrl,
    DateOnly Date
);