using System;
using System.Linq;
using Xunit;
using XcmTriple.Core.DTOs.Product;
using XcmTriple.Core.Enums;
using XcmTriple.Core.Interfaces;
using XcmTriple.Services;

namespace XcmTriple.Tests;

public class ProductServiceTests : IDisposable
{
    private readonly IProductService _productService;

    public ProductServiceTests()
    {
        _productService = new ProductService();
    }

    public void Dispose()
    {
        // Cleanup test data if needed
    }

    // Note: These tests require a database with the Products table.
    // They are integration tests that verify the service layer works with EF Core.
    // To run these tests, ensure the database is created via EF migrations.

    [Fact(Skip = "Requires database with Products table - run after EF migrations")]
    public async Task CreateAsync_ShouldCreateProduct()
    {
        var request = new CreateProductRequest
        {
            Name = "测试产品",
            Code = $"TEST-{Guid.NewGuid():N}".Substring(0, 20),
            Spec = "100g",
            Model = "M1",
            Unit = "盒",
            ValidityPeriod = 2,
            ValidityPeriodType = ValidityPeriodType.Year,
            RecipePath = "/recipes/test.sol",
            IsActive = true
        };

        var result = await _productService.CreateAsync(request);

        Assert.NotEqual(Guid.Empty, result.Id);
        Assert.Equal(request.Name, result.Name);
        Assert.Equal(request.Code, result.Code);
    }

    [Fact(Skip = "Requires database with Products table - run after EF migrations")]
    public async Task GetAllAsync_ShouldReturnPagedResults()
    {
        var request = new ProductQueryRequest { PageIndex = 1, PageSize = 10 };
        var result = await _productService.GetAllAsync(request);

        Assert.NotNull(result.Items);
        Assert.Equal(request.PageIndex, result.PageIndex);
        Assert.Equal(request.PageSize, result.PageSize);
    }

    [Fact(Skip = "Requires database with Products table - run after EF migrations")]
    public async Task GetAllAsync_ShouldFilterByName()
    {
        var request = new ProductQueryRequest { Name = "测试", PageIndex = 1, PageSize = 10 };
        var result = await _productService.GetAllAsync(request);

        foreach (var item in result.Items)
        {
            Assert.Contains("测试", item.Name);
        }
    }

    [Fact(Skip = "Requires database with Products table - run after EF migrations")]
    public async Task DeleteAsync_ShouldSetDeleteFlag()
    {
        var request = new CreateProductRequest
        {
            Name = "待删除产品",
            Code = $"DEL-{Guid.NewGuid():N}".Substring(0, 20),
            IsActive = true
        };
        var created = await _productService.CreateAsync(request);

        var deleted = await _productService.DeleteAsync(created.Id);
        Assert.True(deleted);
    }
}