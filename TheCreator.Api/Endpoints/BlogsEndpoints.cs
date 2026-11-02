using TheCreator.Api.Dtos;
using TheCreator.Api.Services;

namespace TheCreator.Api.Endpoints;

// Defines the endpoints for managing blogs in the API.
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
{
    var blog = await service.GetByIdAsync(id);
    return blog is not null ? Results.Ok(blog) : Results.NotFound();
})
.WithName(GetBlogEndpointName);

        //create a new blog
        group.MapPost("/", async (CreateBlogDto blogDto, IBlogService service) =>
{
    var created = await service.CreateAsync(blogDto);

    return Results.CreatedAtRoute(
        GetBlogEndpointName,
        new { id = created.Id },
        created);
});


        //update a blog
        group.MapPut("/{id}", async (int id, UpdateBlogDto updatedBlog, IBlogService service) =>
 {
     var updated = await service.UpdateAsync(id, updatedBlog);
     return updated ? Results.NoContent() : Results.NotFound();
 });

        //delete a blog
        group.MapDelete("/{id}", async (int id, IBlogService service) =>
  {
      var deleted = await service.DeleteAsync(id);
      return deleted ? Results.NoContent() : Results.NotFound();
  });
    }
}
