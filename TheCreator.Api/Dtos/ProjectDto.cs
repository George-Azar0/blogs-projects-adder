namespace TheCreator.Api.Dtos;

// Represents the data transfer object for a project.
public record ProjectDto(

    int Id,
    string Description,
    string Title,
    string LangType,
    string Image,
    string GitHubUrl,
    DateOnly Date
);