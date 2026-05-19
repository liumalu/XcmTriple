using System;
using Xunit;
using XcmTriple.Core.DTOs.Product;
using XcmTriple.Core.Interfaces;
using XcmTriple.Services;

namespace XcmTriple.Tests;

public class CategoryServiceTests : IDisposable
{
    private readonly ICategoryService _categoryService;

    public CategoryServiceTests()
    {
        _categoryService = new CategoryService();
    }

    public void Dispose()
    {
        // Cleanup if needed
    }

    // Note: These tests require a database with the ProductCategories table.
    // They are integration tests that verify the service layer works with EF Core.
    // To run these tests, ensure the database is created via EF migrations.

    [Fact(Skip = "Requires database with ProductCategories table - run after EF migrations")]
    public async Task CreateAsync_ShouldCreateRootCategory()
    {
        var request = new CreateCategoryRequest
        {
            Name = "测试分类",
            Code = $"CAT-{Guid.NewGuid():N}".Substring(0, 20),
            ParentId = null,
            SortOrder = 1,
            IsActive = true
        };

        var result = await _categoryService.CreateAsync(request);

        Assert.NotEqual(Guid.Empty, result.Id);
        Assert.Equal(request.Name, result.Name);
        Assert.Null(result.ParentId);
        Assert.Equal(1, result.Level);
    }

    [Fact(Skip = "Requires database with ProductCategories table - run after EF migrations")]
    public async Task CreateAsync_ShouldCreateChildCategory()
    {
        var parent = await _categoryService.CreateAsync(new CreateCategoryRequest
        {
            Name = "父分类",
            Code = $"PAR-{Guid.NewGuid():N}".Substring(0, 20),
            SortOrder = 1
        });

        var child = await _categoryService.CreateAsync(new CreateCategoryRequest
        {
            Name = "子分类",
            Code = $"CHI-{Guid.NewGuid():N}".Substring(0, 20),
            ParentId = parent.Id,
            SortOrder = 1
        });

        Assert.Equal(2, child.Level);
    }

    [Fact(Skip = "Requires database with ProductCategories table - run after EF migrations")]
    public async Task GetTreeAsync_ShouldReturnHierarchicalStructure()
    {
        var tree = await _categoryService.GetTreeAsync();
        Assert.NotNull(tree);
    }

    [Fact(Skip = "Requires database with ProductCategories table - run after EF migrations")]
    public async Task DeleteAsync_ShouldDeleteLeafCategory()
    {
        var request = new CreateCategoryRequest
        {
            Name = "待删除分类",
            Code = $"DEL-{Guid.NewGuid():N}".Substring(0, 20),
            SortOrder = 1
        };
        var created = await _categoryService.CreateAsync(request);

        var deleted = await _categoryService.DeleteAsync(created.Id);
        Assert.True(deleted);
    }
}