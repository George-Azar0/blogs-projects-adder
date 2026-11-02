using System.ComponentModel.DataAnnotations;

namespace TheCreator.Api.Dtos;

// Input DTO used when creating or updating a language type.
public record LangTypeInputDto(
    [Required][MinLength(1)][StringLength(50)] string Name
);