using System.ComponentModel.DataAnnotations;

namespace TheCreator.Api.Dtos;

// Represents the data transfer object for creating a blog.
public record CreateBlogDto(
    [Required][MinLength(2)][StringLength(200)] string Description,
   [Required][MinLength(2)][StringLength(200)] string Title,
    [Required] DateOnly Date
);