using Microsoft.EntityFrameworkCore;
using TheCreator.Api.Data;
using TheCreator.Api.Dtos;
using TheCreator.Api.Models;

namespace TheCreator.Api.Services;

// Contains the logic and data access for projects.
// The endpoint only handles HTTP; this class talks to the database.
public class ProjectService(TheCreatorContext dbContext) : IProjectService
{
    // Returns all projects as DTOs, including the name of their language type.
    public async Task<List<ProjectDto>> GetAllAsync()
    {
        return await dbContext.Projects
            // Select directly into the DTO, so no entity leaves this class.
            // EF Core joins the LangType table by itself
            .Select(project => new ProjectDto(
                project.Id,
                project.Description,
                project.Title,
                project.LangType!.Name,
                project.Image,
                project.GitHubUrl,
                project.Date
            ))
            // Read-only query, so EF Core does not need to track the results.
            .AsNoTracking().ToListAsync();
    }

    // Returns one project by id, or null when it does not exist.
    // The endpoint decides what to do with null (404).
    public async Task<ProjectDetailsDto?> GetByIdAsync(int id)
    {
        var project = await dbContext.Projects.FindAsync(id);

        // Convert the entity to a DTO here, so the endpoint never sees an entity.
        return project is null
            ? null
            : new ProjectDetailsDto(
                project.Id,
                project.Description,
                project.Title,
                project.LangTypeID,
                project.Image,
                project.GitHubUrl,
                project.Date
            );
    }

    // Creates a project. Returns null when the LangTypeID does not exist.
public async Task<ProjectDetailsDto?> CreateAsync(CreateProjectDto dto)
{
    // Business rule: a project must belong to an existing language type.
    var langTypeExists = await dbContext.LangTypes.AnyAsync(l => l.Id == dto.LangTypeID);
    if (!langTypeExists)
    {
        return null;
    }

    // Convert the input DTO to an entity. The database generates the Id.
    Project project = new()
    {
        Title = dto.Title,
        Description = dto.Description,
        LangTypeID = dto.LangTypeID,
        Image = dto.Image,
        GitHubUrl = dto.GitHubUrl,
        Date = dto.Date
    };

    dbContext.Projects.Add(project);
    await dbContext.SaveChangesAsync();

    // Convert the saved entity back to a DTO for the response.
    return new ProjectDetailsDto(
        project.Id,
        project.Description,
        project.Title,
        project.LangTypeID,
        project.Image,
        project.GitHubUrl,
        project.Date
    );
}

// Updates a project and reports what happened.
public async Task<ProjectUpdateResult> UpdateAsync(int id, UpdateProjectDto dto)
{
    var existingProject = await dbContext.Projects.FindAsync(id);
    if (existingProject is null)
    {
        return ProjectUpdateResult.NotFound;
    }
    
    var langTypeExists = await dbContext.LangTypes.AnyAsync(l => l.Id == dto.LangTypeID);
    if (!langTypeExists)
    {
        return ProjectUpdateResult.InvalidLangType;
    }
// Update the entity with the new values from the DTO.
    existingProject.Title = dto.Title;
    existingProject.Description = dto.Description;
    existingProject.LangTypeID = dto.LangTypeID;
    existingProject.Image = dto.Image;
    existingProject.GitHubUrl = dto.GitHubUrl;
    existingProject.Date = dto.Date;

    await dbContext.SaveChangesAsync();
    return ProjectUpdateResult.Success;
}

// Deletes a project. Returns false when no project with this id exists.
public async Task<bool> DeleteAsync(int id)
{
    // ExecuteDeleteAsync returns the number of deleted rows.
    var rows = await dbContext.Projects
        .Where(project => project.Id == id).ExecuteDeleteAsync();

    return rows > 0;
}


}