using Microsoft.EntityFrameworkCore;
using XcmTriple.Core.DTOs.Common;
using XcmTriple.Core.Entities;
using XcmTriple.Core.Enums;
using XcmTriple.Core.Interfaces;
using XcmTriple.Infrastructure.Configuration;
using XcmTriple.Infrastructure.Data;

namespace XcmTriple.Services;

public class ProductConfigService : IProductConfigService
{
    public async Task<PagedResponse<ProductConfigDto>> GetByProductIdAsync(Guid productId, PagedRequest request)
    {
        await using var db = new XcmTripleDbContext();
        var query = db.ProductConfigs.Where(c => c.ProductId == productId);

        var totalCount = await query.CountAsync();
        var items = await query
            .Skip((request.PageIndex - 1) * request.PageSize)
            .Take(request.PageSize)
            .Select(c => new ProductConfigDto
            {
                Id = c.Id,
                ProductId = c.ProductId,
                ConfigType = c.ConfigType.ToString(),
                ConfigJson = c.ConfigJson,
                IsActive = c.IsActive,
                CreatedAt = c.CreatedAt
            })
            .ToListAsync();

        return new PagedResponse<ProductConfigDto>
        {
            Items = items,
            TotalCount = totalCount,
            PageIndex = request.PageIndex,
            PageSize = request.PageSize
        };
    }

    public async Task<ProductConfigDto?> GetActiveConfigAsync(Guid productId, ConfigType configType)
    {
        await using var db = new XcmTripleDbContext();
        var config = await db.ProductConfigs
            .FirstOrDefaultAsync(c => c.ProductId == productId && c.ConfigType == configType && c.IsActive);

        return config == null ? null : new ProductConfigDto
        {
            Id = config.Id,
            ProductId = config.ProductId,
            ConfigType = config.ConfigType.ToString(),
            ConfigJson = config.ConfigJson,
            IsActive = config.IsActive,
            CreatedAt = config.CreatedAt
        };
    }

    public async Task<ProductConfigDto> SaveConfigAsync(Guid productId, ConfigType configType, string configJson)
    {
        await using var db = new XcmTripleDbContext();

        // Deactivate existing active configs of same type
        var existingActive = await db.ProductConfigs
            .Where(c => c.ProductId == productId && c.ConfigType == configType && c.IsActive)
            .ToListAsync();
        foreach (var config in existingActive)
        {
            config.IsActive = false;
        }

        // Create new config
        var newConfig = new ProductConfig
        {
            ProductId = productId,
            ConfigType = configType,
            ConfigJson = configJson,
            IsActive = true
        };
        db.ProductConfigs.Add(newConfig);
        await db.SaveChangesAsync();

        // Trigger hot reload
        ConfigurationManager.Instance.SetConfig($"ProductConfig:{productId}:{configType}", configJson);

        return new ProductConfigDto
        {
            Id = newConfig.Id,
            ProductId = newConfig.ProductId,
            ConfigType = newConfig.ConfigType.ToString(),
            ConfigJson = newConfig.ConfigJson,
            IsActive = newConfig.IsActive,
            CreatedAt = newConfig.CreatedAt
        };
    }

    public async Task<bool> SetActiveAsync(Guid configId, bool isActive)
    {
        await using var db = new XcmTripleDbContext();
        var config = await db.ProductConfigs.FindAsync(configId);
        if (config == null) return false;

        config.IsActive = isActive;
        await db.SaveChangesAsync();
        return true;
    }
}