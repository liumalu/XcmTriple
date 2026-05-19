using XcmTriple.Core.DTOs.Common;
using XcmTriple.Core.DTOs.Product;
using XcmTriple.Core.Interfaces;

namespace XcmTriple.Tests;

public class FakeProductService : IProductService
{
    private readonly Dictionary<Guid, ProductDto> _products = new();

    public FakeProductService()
    {
        var p1 = new ProductDto { Id = Guid.NewGuid(), Name = "产品A", Code = "P001", Description = "测试产品1", IsActive = true, CreatedAt = DateTime.UtcNow };
        var p2 = new ProductDto { Id = Guid.NewGuid(), Name = "产品B", Code = "P002", Description = "测试产品2", IsActive = true, CreatedAt = DateTime.UtcNow };
        _products[p1.Id] = p1;
        _products[p2.Id] = p2;
    }

    public Task<PagedResponse<ProductDto>> GetAllAsync(ProductQueryRequest request)
    {
        var query = _products.Values.AsEnumerable();

        if (!string.IsNullOrWhiteSpace(request.Name))
            query = query.Where(p => p.Name.Contains(request.Name));
        if (!string.IsNullOrWhiteSpace(request.Code))
            query = query.Where(p => p.Code == request.Code);
        if (request.CategoryId.HasValue)
            query = query.Where(p => p.CategoryId == request.CategoryId.Value);
        if (request.IsActive.HasValue)
            query = query.Where(p => p.IsActive == request.IsActive.Value);

        var items = query.ToList();
        return Task.FromResult(new PagedResponse<ProductDto>
        {
            Items = items,
            TotalCount = items.Count,
            PageIndex = request.PageIndex,
            PageSize = request.PageSize
        });
    }

    public Task<ProductDto?> GetByIdAsync(Guid id)
    {
        _products.TryGetValue(id, out var product);
        return Task.FromResult<ProductDto?>(product);
    }

    public Task<ProductDto?> GetByCodeAsync(string code)
    {
        var product = _products.Values.FirstOrDefault(p => p.Code == code);
        return Task.FromResult<ProductDto?>(product);
    }

    public Task<ProductDto> CreateAsync(CreateProductRequest request)
    {
        var product = new ProductDto
        {
            Id = Guid.NewGuid(),
            Name = request.Name,
            Code = request.Code,
            CategoryId = request.CategoryId,
            CategoryName = "",
            Spec = request.Spec,
            Model = request.Model,
            Unit = request.Unit,
            ValidityPeriod = request.ValidityPeriod,
            ValidityPeriodType = request.ValidityPeriodType,
            RecipePath = request.RecipePath,
            Description = request.Description,
            IsActive = request.IsActive,
            CreatedAt = DateTime.UtcNow
        };
        _products[product.Id] = product;
        return Task.FromResult(product);
    }

    public Task<ProductDto> UpdateAsync(Guid id, UpdateProductRequest request)
    {
        if (_products.TryGetValue(id, out var product))
        {
            if (!string.IsNullOrEmpty(request.Name)) product.Name = request.Name;
            if (request.Spec != null) product.Spec = request.Spec;
            if (request.Model != null) product.Model = request.Model;
            if (request.Unit != null) product.Unit = request.Unit;
            if (request.ValidityPeriod.HasValue) product.ValidityPeriod = request.ValidityPeriod.Value;
            if (request.ValidityPeriodType.HasValue) product.ValidityPeriodType = request.ValidityPeriodType.Value;
            if (request.RecipePath != null) product.RecipePath = request.RecipePath;
            if (request.Description != null) product.Description = request.Description;
            if (request.IsActive.HasValue) product.IsActive = request.IsActive.Value;
        }
        return Task.FromResult(product!);
    }

    public Task<bool> DeleteAsync(Guid id) => Task.FromResult(_products.Remove(id));

    public Task<byte[]> ExportAsync(ProductQueryRequest request) => Task.FromResult<byte[]>(Array.Empty<byte>());

    public Task<int> ImportAsync(byte[] fileBytes) => Task.FromResult(0);
}