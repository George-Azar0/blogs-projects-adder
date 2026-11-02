using System.ComponentModel.DataAnnotations;

namespace TheCreator.Api.Dtos;

// Represents the data transfer object for creating a project.
public record CreateProjectDto(

  [Required][MinLength(10)][StringLength(300)]  string Description,
  [Required] [MinLength(2)][StringLength(100)] string Title,
  [Required]  int LangTypeID,
    string Image,
    [Required][Url][StringLength(300)] string GitHubUrl,
    [Required] DateOnly Date
);