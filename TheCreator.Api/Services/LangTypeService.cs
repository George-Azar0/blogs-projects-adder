using Microsoft.EntityFrameworkCore;
using TheCreator.Api.Data;
using TheCreator.Api.Dtos;
using TheCreator.Api.Models;

namespace TheCreator.Api.Services;

// Contains the logic and data access for language types.
public class LangTypeService(TheCreatorContext dbContext) : ILangTypeService
{
    // Returns all language types as DTOs.
    public async Task<List<LangTypeDto>> GetAllAsync()
    {
        return await dbContext.LangTypes
            .Select(langType => new LangTypeDto(langType.Id, langType.Name))
            .AsNoTracking()
            .ToListAsync();
    }

    // Returns one language type, or null when it does not exist.
    public async Task<LangTypeDto?> GetByIdAsync(int id)
    {   // Find the language type with the specified ID in the database.
        var langType = await dbContext.LangTypes.FindAsync(id);

        return langType is null
            ? null
            : new LangTypeDto(langType.Id, langType.Name);
    }

    // Creates a language type and returns it as a DTO.
    public async Task<LangTypeDto> CreateAsync(LangTypeInputDto dto)
    {
        LangType langType = new() { Name = dto.Name };

     // Add the new language type to the database and save changes.
        dbContext.LangTypes.Add(langType);
        await dbContext.SaveChangesAsync();

        return new LangTypeDto(langType.Id, langType.Name);
    }

    // Updates a language type. Returns false when it does not exist.
    public async Task<bool> UpdateAsync(int id, LangTypeInputDto dto)
    {
        var existing = await dbContext.LangTypes.FindAsync(id);
        if (existing is null)
        {
            return false;
        }
       // Update the name of the existing language type.
        existing.Name = dto.Name;

        await dbContext.SaveChangesAsync();
        return true;
    }

    // Deletes a language type, unless projects still use it.
    public async Task<LangTypeDeleteResult> DeleteAsync(int id)
    {
        var langType = await dbContext.LangTypes.FindAsync(id);
        if (langType is null)
        {
            return LangTypeDeleteResult.NotFound;
        }

        // Business rule: a language type that is still used cannot be deleted.
        var inUse = await dbContext.Projects.AnyAsync(project => project.LangTypeID == id);
        if (inUse)
        {
            return LangTypeDeleteResult.InUse;
        }

        dbContext.LangTypes.Remove(langType);
        await dbContext.SaveChangesAsync();
        return LangTypeDeleteResult.Success;
    }
}