using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using XcmTriple.Core.DTOs.Product;
using XcmTriple.Core.Entities;
using XcmTriple.Core.Interfaces;
using XcmTriple.Infrastructure.Data;

namespace XcmTriple.Services;

public class CategoryService : ICategoryService
{
    public async Task<List<CategoryTreeDto>> GetTreeAsync()
    {
        await using var db = new XcmTripleDbContext();
        var categories = await db.ProductCategories
            .Where(c => !c.DeleteFlag)
            .OrderBy(c => c.SortOrder)
            .ToListAsync();

        return BuildTree(categories, null);
    }

    private static List<CategoryTreeDto> BuildTree(List<ProductCategory> all, Guid? parentId)
    {
        return all.Where(c => c.ParentId == parentId)
            .Select(c => new CategoryTreeDto
            {
                Id = c.Id,
                Name = c.Name,
                Code = c.Code,
                Level = c.Level,
                SortOrder = c.SortOrder,
                IsActive = c.IsActive,
                Children = BuildTree(all, c.Id)
            }).ToList();
    }

    public async Task<CategoryDto?> GetByIdAsync(Guid id)
    {
        await using var db = new XcmTripleDbContext();
        var c = await db.ProductCategories.FirstOrDefaultAsync(x => x.Id == id && !x.DeleteFlag);
        if (c == null) return null;

        string parentName = "";
        if (c.ParentId != null)
        {
            var parent = await db.ProductCategories.FirstOrDefaultAsync(x => x.Id == c.ParentId);
            parentName = parent?.Name ?? "";
        }

        return new CategoryDto
        {
            Id = c.Id,
            Name = c.Name,
            Code = c.Code,
            ParentId = c.ParentId,
            ParentName = parentName,
            Level = c.Level,
            SortOrder = c.SortOrder,
            IsActive = c.IsActive,
            CreatedAt = c.CreatedAt,
            CreatedByName = c.CreatedByName
        };
    }

    public async Task<CategoryDto> CreateAsync(CreateCategoryRequest request)
    {
        await using var db = new XcmTripleDbContext();

        var parent = request.ParentId != null
            ? await db.ProductCategories.FirstOrDefaultAsync(x => x.Id == request.ParentId)
            : null;

        var level = parent != null ? parent.Level + 1 : 1;
        if (level > 3)
            throw new InvalidOperationException("分类最多支持3级");

        var entity = new ProductCategory
        {
            Name = request.Name,
            Code = request.Code,
            ParentId = request.ParentId,
            Level = level,
            SortOrder = request.SortOrder,
            IsActive = request.IsActive
        };

        db.ProductCategories.Add(entity);
        await db.SaveChangesAsync();

        return (await GetByIdAsync(entity.Id))!;
    }

    public async Task<CategoryDto> UpdateAsync(Guid id, UpdateCategoryRequest request)
    {
        await using var db = new XcmTripleDbContext();
        var entity = await db.ProductCategories.FirstOrDefaultAsync(x => x.Id == id && !x.DeleteFlag);
        if (entity == null)
            throw new InvalidOperationException("分类不存在");

        if (request.Name != null) entity.Name = request.Name;
        if (request.SortOrder.HasValue) entity.SortOrder = request.SortOrder.Value;
        if (request.IsActive.HasValue) entity.IsActive = request.IsActive.Value;
        entity.UpdatedAt = DateTime.UtcNow;

        await db.SaveChangesAsync();
        return (await GetByIdAsync(id))!;
    }

    public async Task<bool> DeleteAsync(Guid id)
    {
        await using var db = new XcmTripleDbContext();

        // 检查是否有产品关联
        var hasProducts = await db.Products.AnyAsync(p => p.CategoryId == id && !p.DeleteFlag);
        if (hasProducts)
            throw new InvalidOperationException("该分类下存在产品，无法删除");

        // 检查是否有子分类
        var hasChildren = await db.ProductCategories.AnyAsync(c => c.ParentId == id && !c.DeleteFlag);
        if (hasChildren)
            throw new InvalidOperationException("该分类下存在子分类，无法删除");

        var entity = await db.ProductCategories.FirstOrDefaultAsync(x => x.Id == id);
        if (entity == null) return false;

        entity.DeleteFlag = true;
        entity.UpdatedAt = DateTime.UtcNow;
        await db.SaveChangesAsync();
        return true;
    }
}