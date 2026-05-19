using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using XcmTriple.Core.DTOs;
using XcmTriple.Core.DTOs.Common;
using XcmTriple.Core.Entities;
using XcmTriple.Core.Interfaces;
using XcmTriple.Infrastructure.Data;

namespace XcmTriple.Services;

public class RecipeService : IRecipeService
{
    public async Task<PagedResponse<RecipeDto>> GetAllAsync(RecipeQueryRequest request)
    {
        await using var db = new XcmTripleDbContext();
        var query = db.Recipes.Where(r => !r.DeleteFlag).AsQueryable();

        // 名称模糊搜索
        if (!string.IsNullOrWhiteSpace(request.Name))
            query = query.Where(r => r.Name.Contains(request.Name));

        // 产品筛选
        if (request.ProductId.HasValue)
            query = query.Where(r => r.ProductId == request.ProductId.Value);

        // 启用状态筛选
        if (request.IsActive.HasValue)
            query = query.Where(r => r.IsActive == request.IsActive.Value);

        var totalCount = await query.CountAsync();
        var items = await query
            .Include(r => r.Product)
            .OrderByDescending(r => r.CreatedAt)
            .Skip((request.PageIndex - 1) * request.PageSize)
            .Take(request.PageSize)
            .Select(r => new RecipeDto
            {
                Id = r.Id,
                ProductId = r.ProductId,
                ProductName = r.Product.Name,
                Name = r.Name,
                RecipePath = r.RecipePath,
                Params = r.Params,
                IsActive = r.IsActive,
                CreatedAt = r.CreatedAt,
                CreatedByName = r.CreatedByName
            })
            .ToListAsync();

        return new PagedResponse<RecipeDto>
        {
            Items = items,
            TotalCount = totalCount,
            PageIndex = request.PageIndex,
            PageSize = request.PageSize
        };
    }

    public async Task<RecipeDto?> GetByIdAsync(Guid id)
    {
        await using var db = new XcmTripleDbContext();
        var recipe = await db.Recipes
            .Include(r => r.Product)
            .FirstOrDefaultAsync(r => r.Id == id && !r.DeleteFlag);
        return recipe == null ? null : MapToDto(recipe);
    }

    public async Task<RecipeDto> CreateAsync(CreateRecipeRequest request)
    {
        await using var db = new XcmTripleDbContext();

        var recipe = new Recipe
        {
            ProductId = request.ProductId,
            Name = request.Name,
            RecipePath = request.RecipePath,
            Params = request.Params,
            IsActive = request.IsActive
        };

        db.Recipes.Add(recipe);
        await db.SaveChangesAsync();

        // Reload with Product for Dto mapping
        recipe = await db.Recipes.Include(r => r.Product).FirstAsync(r => r.Id == recipe.Id);
        return MapToDto(recipe);
    }

    public async Task<RecipeDto> UpdateAsync(Guid id, UpdateRecipeRequest request)
    {
        await using var db = new XcmTripleDbContext();
        var recipe = await db.Recipes
            .Include(r => r.Product)
            .FirstOrDefaultAsync(r => r.Id == id && !r.DeleteFlag)
            ?? throw new InvalidOperationException($"Recipe {id} not found");

        if (request.Name != null) recipe.Name = request.Name;
        if (request.RecipePath != null) recipe.RecipePath = request.RecipePath;
        if (request.Params != null) recipe.Params = request.Params;
        if (request.IsActive.HasValue) recipe.IsActive = request.IsActive.Value;

        recipe.UpdatedAt = DateTime.UtcNow;

        await db.SaveChangesAsync();
        return MapToDto(recipe);
    }

    public async Task<bool> DeleteAsync(Guid id)
    {
        await using var db = new XcmTripleDbContext();
        var recipe = await db.Recipes.FirstOrDefaultAsync(r => r.Id == id && !r.DeleteFlag);
        if (recipe == null) return false;

        recipe.DeleteFlag = true;
        recipe.UpdatedAt = DateTime.UtcNow;
        await db.SaveChangesAsync();
        return true;
    }

    public async Task<List<RecipeDto>> GetByProductIdAsync(Guid productId)
    {
        await using var db = new XcmTripleDbContext();
        var recipes = await db.Recipes
            .Include(r => r.Product)
            .Where(r => r.ProductId == productId && !r.DeleteFlag)
            .OrderByDescending(r => r.CreatedAt)
            .ToListAsync();

        return recipes.Select(MapToDto).ToList();
    }

    private static RecipeDto MapToDto(Recipe recipe) => new()
    {
        Id = recipe.Id,
        ProductId = recipe.ProductId,
        ProductName = recipe.Product?.Name ?? string.Empty,
        Name = recipe.Name,
        RecipePath = recipe.RecipePath,
        Params = recipe.Params,
        IsActive = recipe.IsActive,
        CreatedAt = recipe.CreatedAt,
        CreatedByName = recipe.CreatedByName
    };
}