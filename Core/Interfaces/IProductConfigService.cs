using XcmTriple.Core.DTOs.Common;
using XcmTriple.Core.Enums;

namespace XcmTriple.Core.Interfaces;

public interface IProductConfigService
{
    Task<PagedResponse<ProductConfigDto>> GetByProductIdAsync(Guid productId, PagedRequest request);
    Task<ProductConfigDto?> GetActiveConfigAsync(Guid productId, ConfigType configType);
    Task<ProductConfigDto> SaveConfigAsync(Guid productId, ConfigType configType, string configJson);
    Task<bool> SetActiveAsync(Guid configId, bool isActive);
}

public class ProductConfigDto
{
    public Guid Id { get; set; }
    public Guid ProductId { get; set; }
    public string ConfigType { get; set; } = string.Empty;
    public string ConfigJson { get; set; } = string.Empty;
    public bool IsActive { get; set; }
    public DateTime CreatedAt { get; set; }
}