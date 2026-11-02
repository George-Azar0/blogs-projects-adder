using TheCreator.Api.Dtos;

namespace TheCreator.Api.Services;

public interface IProjectService
{
    Task<List<ProjectDto>> GetAllAsync();
    Task<ProjectDetailsDto?> GetByIdAsync(int id);
    Task<ProjectDetailsDto?> CreateAsync(CreateProjectDto dto);
    Task<ProjectUpdateResult> UpdateAsync(int id, UpdateProjectDto dto);
    Task<bool> DeleteAsync(int id);
}
