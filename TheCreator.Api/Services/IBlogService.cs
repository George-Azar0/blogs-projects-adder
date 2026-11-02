using TheCreator.Api.Dtos;

namespace TheCreator.Api.Services;

public interface IBlogService
{
    Task<List<BlogDto>> GetAllAsync();
    Task<BlogDto?> GetByIdAsync(int id);
    Task<BlogDto> CreateAsync(CreateBlogDto dto);
    Task<bool> UpdateAsync(int id, UpdateBlogDto dto);
    Task<bool> DeleteAsync(int id);
}