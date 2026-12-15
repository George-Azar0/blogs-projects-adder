
using TheCreator.Api.Dtos;
using TheCreator.Api.Services;

namespace TheCreator.Api.Endpoints;

// Defines the endpoints for managing language types in the API.
public static class LangTypesEndpoints
{
    // The name of the endpoint for retrieving a language type by its ID.
    const string GetLangTypeEndpointName = "GetLangType";

    // Maps the endpoints for managing language types to the specified WebApplication instance.
    public static void MapLangTypesEndpoints(this WebApplication app)
    {
        // Define a group for the language types endpoints
        var group = app.MapGroup("/api/langtypes");

        //get all language types
        group.MapGet("/", async (ILangTypeService service) =>
    Results.Ok(await service.GetAllAsync()));

        //get language type by id
        group.MapGet("/{id}", async (int id, ILangTypeService service) =>
                {
                    // Find the language type with the specified ID in the database.
                    var langType = await service.GetByIdAsync(id);

                    // Return the language type if found, otherwise return NotFound.
                    return langType is not null ? Results.Ok(langType) : Results.NotFound();

                })
                .WithName(GetLangTypeEndpointName);

        //create a new language type
        group.MapPost("/", async (LangTypeInputDto langTypeDto, ILangTypeService service) =>
{

    var created = await service.CreateAsync(langTypeDto);

    return Results.CreatedAtRoute(
        GetLangTypeEndpointName,
        new { id = created.Id },
        created);
}).AddEndpointFilter<AntiforgeryEndpointFilter>().RequireAuthorization("CanEditContent");

        //update a language type
        group.MapPut("/{id}", async (int id, LangTypeInputDto updated, ILangTypeService service) =>
 {
     var success = await service.UpdateAsync(id, updated);
     return success ? Results.NoContent() : Results.NotFound();
 }).AddEndpointFilter<AntiforgeryEndpointFilter>().RequireAuthorization("CanEditContent");

        //delete a language type
        group.MapDelete("/{id}", async (int id, ILangTypeService service) =>
{
    var result = await service.DeleteAsync(id);

    // Translate the service outcome into an HTTP result.
    return result switch
    {
        LangTypeDeleteResult.NotFound => Results.NotFound(),
        LangTypeDeleteResult.InUse => Results.Conflict("This language type is used by projects."),
        _ => Results.NoContent()
    };
}).AddEndpointFilter<AntiforgeryEndpointFilter>().RequireAuthorization("CanEditContent");
    }
}

