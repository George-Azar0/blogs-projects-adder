using Microsoft.EntityFrameworkCore;
using TheCreator.Api.Data;
using TheCreator.Api.Dtos;
using TheCreator.Api.Models;

namespace TheCreator.Api.Services;

// Contains the logic and data access for blogs.
// The endpoint only handles HTTP; this class talks to the database.
// The service class implements the IBlogService interface and provides methods for managing blogs in the application.
// The service class interacts with the database context (TheCreatorContext) to perform CRUD operations on blogs.
public class BlogService(TheCreatorContext dbContext) : IBlogService
{
    // Returns all blogs as DTOs.
    public async Task<List<BlogDto>> GetAllAsync()
    {
        return await dbContext.Blogs
        .Select(blog => new BlogDto(
            blog.Id,
            blog.Description,
            blog.Title,
            blog.Date
        )).AsNoTracking().ToListAsync();
    }

    public async Task<BlogDto?> GetByIdAsync(int id)
    {
        // Find the blog with the specified ID in the database.
        var blog = await dbContext.Blogs.FindAsync(id);
        // Return the blog details if found
        return blog is null ? null : new BlogDto(blog.Id, blog.Description, blog.Title, blog.Date);
    }

    // Creates a blog and returns it as a DTO.
    public async Task<BlogDto> CreateAsync(CreateBlogDto dto)
    {
        // Convert the input DTO to an entity. The database generates the Id.
        Blog blog = new()
        {
            Title = dto.Title,
            Description = dto.Description,
            Date = dto.Date
        };

        dbContext.Blogs.Add(blog);
        await dbContext.SaveChangesAsync();
        // Return the created blog as a DTO.
        return new BlogDto(blog.Id, blog.Description, blog.Title, blog.Date);
    }

    // Updates a blog. Returns false when it does not exist.
    public async Task<bool> UpdateAsync(int id, UpdateBlogDto dto)
    {
        var existingBlog = await dbContext.Blogs.FindAsync(id);
        if (existingBlog is null)
        {
            return false;
        }
        // Update the properties of the existing blog with the values from the updated blog DTO.
        existingBlog.Title = dto.Title;
        existingBlog.Description = dto.Description;
        existingBlog.Date = dto.Date;

        await dbContext.SaveChangesAsync();
        return true;
    }

    // Deletes a blog. Returns false when it does not exist.
    public async Task<bool> DeleteAsync(int id)
    {
        // Delete the blog with the specified ID from the database.
        var rows = await dbContext.Blogs.Where(blog => blog.Id == id).ExecuteDeleteAsync();

        return rows > 0;
    }
}