using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using XcmTriple.Core.DTOs.Product;

namespace XcmTriple.Core.Interfaces;

public interface ICategoryService
{
    Task<List<CategoryTreeDto>> GetTreeAsync();
    Task<CategoryDto?> GetByIdAsync(Guid id);
    Task<CategoryDto> CreateAsync(CreateCategoryRequest request);
    Task<CategoryDto> UpdateAsync(Guid id, UpdateCategoryRequest request);
    Task<bool> DeleteAsync(Guid id);
}