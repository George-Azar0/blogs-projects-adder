
using TheCreator.Api.Dtos;
using TheCreator.Api.Services;

namespace TheCreator.Api.Endpoints;

// Defines the endpoints for managing projects in the API.
public static class ProjectsEndpoints
{
    // The name of the endpoint for retrieving a project by its ID.
    const string GetProjectEndpointName = "GetProject";

    // Maps the endpoints for managing projects to the specified WebApplication instance.
    public static void MapProjectsEndpoints(this WebApplication app)
    {
        // Define a group for the projects endpoints
        var group = app.MapGroup("/api/projects");

        // get all projects
        group.MapGet("/", async (IProjectService service) =>
            Results.Ok(await service.GetAllAsync()));

        //get project by id
        group.MapGet("/{id}", async (int id, IProjectService service) =>
 {
     // Ask the service for the project.
     var project = await service.GetByIdAsync(id);

     // The endpoint decides the HTTP result: 200 if found, otherwise 404.
     return project is not null ? Results.Ok(project) : Results.NotFound();
 }) .WithName(GetProjectEndpointName);


        //create a new project
       group.MapPost("/", async (CreateProjectDto projectDto, IProjectService service) =>
{
    var created = await service.CreateAsync(projectDto);

    // null means the LangTypeID does not exist: 400.
    if (created is null)
    {
        return Results.BadRequest("Invalid LangTypeID.");
    }

    return Results.CreatedAtRoute(GetProjectEndpointName,new { id = created.Id }, created);
}).AddEndpointFilter<AntiforgeryEndpointFilter>().RequireAuthorization("CanEditContent");

        //update a project
        group.MapPut("/{id}", async (int id, UpdateProjectDto updatedProject, IProjectService service) =>
{
    var result = await service.UpdateAsync(id, updatedProject);

    // Translate the service outcome into an HTTP result.
    return result switch
    {
        ProjectUpdateResult.NotFound => Results.NotFound(),
        ProjectUpdateResult.InvalidLangType => Results.BadRequest("Invalid LangTypeID."), _ => Results.NoContent()
    };
}).AddEndpointFilter<AntiforgeryEndpointFilter>().RequireAuthorization("CanEditContent");

        //delete a project
        group.MapDelete("/{id}", async (int id, IProjectService service) =>
{
    // 404 when nothing was deleted, otherwise 204.
    var deleted = await service.DeleteAsync(id);
    return deleted ? Results.NoContent() : Results.NotFound();
}).AddEndpointFilter<AntiforgeryEndpointFilter>().RequireAuthorization("CanEditContent");
    }
}
