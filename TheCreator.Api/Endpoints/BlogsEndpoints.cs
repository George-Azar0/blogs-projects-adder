using TheCreator.Api.Dtos;
using TheCreator.Api.Services;

namespace TheCreator.Api.Endpoints;

// Defines the endpoints for managing blogs in the API.
// The BlogsEndpoints class provides methods to map the HTTP endpoints for retrieving, creating, updating, and deleting blogs.
// The endpoints are grouped under the "/api/blogs" route and utilize the IBlogService to perform the necessary operations on the blog data.
public static class BlogsEndpoints
{
    // The name of the endpoint for retrieving a blog by its ID.
    const string GetBlogEndpointName = "GetBlog";

    // Maps the endpoints for managing blogs to the specified WebApplication instance.
    public static void MapBlogsEndpoints(this WebApplication app)
    {
        // Define a group for the blogs endpoints
        var group = app.MapGroup("/api/blogs");

        //get all blogs
        group.MapGet("/", async (IBlogService service) =>
    Results.Ok(await service.GetAllAsync()));

        //get blog by id
        group.MapGet("/{id}", async (int id, IBlogService service) =>
{   // Retrieve the blog by its ID using the service
    // If the blog is found, return it with an OK response; otherwise, return a NotFound response
    var blog = await service.GetByIdAsync(id);
    return blog is not null ? Results.Ok(blog) : Results.NotFound();
})
.WithName(GetBlogEndpointName);

        //create a new blog
        group.MapPost("/", async (CreateBlogDto blogDto, IBlogService service) =>
{// Create a new blog using the provided DTO and the service
    var created = await service.CreateAsync(blogDto);
// Return a CreatedAtRoute response with the location of the newly created blog
// The response includes the route name, route values (including the new blog's ID), and the created blog object
    return Results.CreatedAtRoute(
        GetBlogEndpointName,
        new { id = created.Id },
        created);
}).AddEndpointFilter<AntiforgeryEndpointFilter>().RequireAuthorization("CanEditContent");


        //update a blog
        group.MapPut("/{id}", async (int id, UpdateBlogDto updatedBlog, IBlogService service) =>
 {// Update the blog with the specified ID using the provided DTO and the service
     var updated = await service.UpdateAsync(id, updatedBlog);
     return updated ? Results.NoContent() : Results.NotFound();
 }).AddEndpointFilter<AntiforgeryEndpointFilter>().RequireAuthorization("CanEditContent");

        //delete a blog
        group.MapDelete("/{id}", async (int id, IBlogService service) =>
  {
// Delete the blog with the specified ID using the service
      var deleted = await service.DeleteAsync(id);
      return deleted ? Results.NoContent() : Results.NotFound();
  }).AddEndpointFilter<AntiforgeryEndpointFilter>().RequireAuthorization("CanEditContent");
    }
}
