using TheCreator.Api.Dtos;

namespace TheCreator.Api.Services;

public interface ILangTypeService
{
    Task<List<LangTypeDto>> GetAllAsync();
    Task<LangTypeDto?> GetByIdAsync(int id);
    Task<LangTypeDto> CreateAsync(LangTypeInputDto dto);
    Task<bool> UpdateAsync(int id, LangTypeInputDto dto);
    Task<LangTypeDeleteResult> DeleteAsync(int id);
}