using XcmTriple.Core.DTOs;
using XcmTriple.Core.DTOs.Common;

namespace XcmTriple.Core.Interfaces;

public interface IRecipeService
{
    Task<PagedResponse<RecipeDto>> GetAllAsync(RecipeQueryRequest request);
    Task<RecipeDto?> GetByIdAsync(Guid id);
    Task<RecipeDto> CreateAsync(CreateRecipeRequest request);
    Task<RecipeDto> UpdateAsync(Guid id, UpdateRecipeRequest request);
    Task<bool> DeleteAsync(Guid id);
    Task<List<RecipeDto>> GetByProductIdAsync(Guid productId);
}