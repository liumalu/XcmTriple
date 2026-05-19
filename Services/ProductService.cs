using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using XcmTriple.Core.DTOs.Common;
using XcmTriple.Core.DTOs.Product;
using XcmTriple.Core.Entities;
using XcmTriple.Core.Interfaces;
using XcmTriple.Infrastructure.Data;

namespace XcmTriple.Services;

public class ProductService : IProductService
{
    public async Task<PagedResponse<ProductDto>> GetAllAsync(ProductQueryRequest request)
    {
        await using var db = new XcmTripleDbContext();
        var query = db.Products.Where(p => !p.DeleteFlag).AsQueryable();

        // 名称模糊搜索
        if (!string.IsNullOrWhiteSpace(request.Name))
            query = query.Where(p => p.Name.Contains(request.Name));

        // 代码精确搜索
        if (!string.IsNullOrWhiteSpace(request.Code))
            query = query.Where(p => p.Code == request.Code);

        // 分类筛选
        if (request.CategoryId.HasValue)
            query = query.Where(p => p.CategoryId == request.CategoryId.Value);

        // 启用状态筛选
        if (request.IsActive.HasValue)
            query = query.Where(p => p.IsActive == request.IsActive.Value);

        var totalCount = await query.CountAsync();
        var items = await query
            .OrderByDescending(p => p.CreatedAt)
            .Skip((request.PageIndex - 1) * request.PageSize)
            .Take(request.PageSize)
            .Select(p => new ProductDto
            {
                Id = p.Id,
                Name = p.Name,
                Code = p.Code,
                CategoryId = p.CategoryId,
                CategoryName = p.CategoryName,
                Spec = p.Spec,
                Model = p.Model,
                Unit = p.Unit,
                ValidityPeriod = p.ValidityPeriod,
                ValidityPeriodType = p.ValidityPeriodType,
                RecipePath = p.RecipePath,
                Description = p.Description,
                IsActive = p.IsActive,
                CreatedAt = p.CreatedAt,
                CreatedByName = p.CreatedByName
            })
            .ToListAsync();

        return new PagedResponse<ProductDto>
        {
            Items = items,
            TotalCount = totalCount,
            PageIndex = request.PageIndex,
            PageSize = request.PageSize
        };
    }

    public async Task<ProductDto?> GetByIdAsync(Guid id)
    {
        await using var db = new XcmTripleDbContext();
        var product = await db.Products.FirstOrDefaultAsync(p => p.Id == id && !p.DeleteFlag);
        return product == null ? null : MapToDto(product);
    }

    public async Task<ProductDto?> GetByCodeAsync(string code)
    {
        await using var db = new XcmTripleDbContext();
        var product = await db.Products.FirstOrDefaultAsync(p => p.Code == code && !p.DeleteFlag);
        return product == null ? null : MapToDto(product);
    }

    public async Task<ProductDto> CreateAsync(CreateProductRequest request)
    {
        await using var db = new XcmTripleDbContext();

        // 填充冗余分类名称
        string categoryName = "";
        if (request.CategoryId.HasValue)
        {
            var cat = await db.ProductCategories.FirstOrDefaultAsync(c => c.Id == request.CategoryId.Value);
            categoryName = cat?.Name ?? "";
        }

        var product = new Product
        {
            Name = request.Name,
            Code = request.Code,
            CategoryId = request.CategoryId,
            CategoryName = categoryName,
            Spec = request.Spec,
            Model = request.Model,
            Unit = request.Unit,
            ValidityPeriod = request.ValidityPeriod,
            ValidityPeriodType = request.ValidityPeriodType,
            RecipePath = request.RecipePath,
            Description = request.Description,
            IsActive = request.IsActive
        };

        db.Products.Add(product);
        await db.SaveChangesAsync();
        return MapToDto(product);
    }

    public async Task<ProductDto> UpdateAsync(Guid id, UpdateProductRequest request)
    {
        await using var db = new XcmTripleDbContext();
        var product = await db.Products.FirstOrDefaultAsync(p => p.Id == id && !p.DeleteFlag)
            ?? throw new InvalidOperationException($"Product {id} not found");

        if (request.Name != null) product.Name = request.Name;

        if (request.CategoryId.HasValue)
        {
            product.CategoryId = request.CategoryId;
            var cat = await db.ProductCategories.FirstOrDefaultAsync(c => c.Id == request.CategoryId.Value);
            product.CategoryName = cat?.Name ?? "";
        }

        if (request.Spec != null) product.Spec = request.Spec;
        if (request.Model != null) product.Model = request.Model;
        if (request.Unit != null) product.Unit = request.Unit;
        if (request.ValidityPeriod.HasValue) product.ValidityPeriod = request.ValidityPeriod.Value;
        if (request.ValidityPeriodType.HasValue) product.ValidityPeriodType = request.ValidityPeriodType.Value;
        if (request.RecipePath != null) product.RecipePath = request.RecipePath;
        if (request.Description != null) product.Description = request.Description;
        if (request.IsActive.HasValue) product.IsActive = request.IsActive.Value;

        product.UpdatedAt = DateTime.UtcNow;

        await db.SaveChangesAsync();
        return MapToDto(product);
    }

    public async Task<bool> DeleteAsync(Guid id)
    {
        await using var db = new XcmTripleDbContext();
        var product = await db.Products.FirstOrDefaultAsync(p => p.Id == id && !p.DeleteFlag);
        if (product == null) return false;

        product.DeleteFlag = true;
        product.UpdatedAt = DateTime.UtcNow;
        await db.SaveChangesAsync();
        return true;
    }

    public Task<byte[]> ExportAsync(ProductQueryRequest request)
    {
        // TODO: 实现 Excel 导出
        throw new NotImplementedException();
    }

    public Task<int> ImportAsync(byte[] fileBytes)
    {
        // TODO: 实现 Excel 导入
        throw new NotImplementedException();
    }

    private static ProductDto MapToDto(Product product) => new()
    {
        Id = product.Id,
        Name = product.Name,
        Code = product.Code,
        CategoryId = product.CategoryId,
        CategoryName = product.CategoryName,
        Spec = product.Spec,
        Model = product.Model,
        Unit = product.Unit,
        ValidityPeriod = product.ValidityPeriod,
        ValidityPeriodType = product.ValidityPeriodType,
        RecipePath = product.RecipePath,
        Description = product.Description,
        IsActive = product.IsActive,
        CreatedAt = product.CreatedAt,
        CreatedByName = product.CreatedByName
    };
}