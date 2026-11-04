using TheCreator.Api.Dtos;

namespace TheCreator.Api.Services;

// service interface for managing blogs
// The IBlogService interface defines the contract for managing blogs in the application.
// It declares methods for retrieving, creating, updating, and deleting blogs, which are implemented by the BlogService class.
public interface IBlogService
{
    Task<List<BlogDto>> GetAllAsync();
    Task<BlogDto?> GetByIdAsync(int id);
    Task<BlogDto> CreateAsync(CreateBlogDto dto);
    Task<bool> UpdateAsync(int id, UpdateBlogDto dto);
    Task<bool> DeleteAsync(int id);
}