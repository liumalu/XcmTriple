using System;
using System.Collections.Generic;
using Moq;
using Xunit;
using XcmTriple.App.ViewModels.Product;
using XcmTriple.Core.DTOs.Common;
using XcmTriple.Core.DTOs.Product;
using XcmTriple.Core.Enums;
using XcmTriple.Core.Interfaces;

namespace XcmTriple.Tests;

public class ProductListViewModelTests
{
    private readonly Mock<IProductService> _mockProductService;
    private readonly Mock<ICategoryService> _mockCategoryService;

    public ProductListViewModelTests()
    {
        _mockProductService = new Mock<IProductService>();
        _mockCategoryService = new Mock<ICategoryService>();

        _mockProductService.Setup(s => s.GetAllAsync(It.IsAny<ProductQueryRequest>()))
            .ReturnsAsync(new PagedResponse<ProductDto>
            {
                Items = new List<ProductDto>(),
                TotalCount = 0,
                PageIndex = 1,
                PageSize = 10
            });

        _mockCategoryService.Setup(s => s.GetTreeAsync())
            .ReturnsAsync(new List<CategoryTreeDto>());
    }

    [Fact]
    public void PageSizeOptions_ShouldContainExpectedValues()
    {
        var vm = new ProductListViewModel(_mockProductService.Object, _mockCategoryService.Object);

        Assert.Contains(10, vm.PageSizeOptions);
        Assert.Contains(20, vm.PageSizeOptions);
        Assert.Contains(50, vm.PageSizeOptions);
        Assert.Contains(100, vm.PageSizeOptions);
    }

    [Fact]
    public void DefaultPageSize_ShouldBe10()
    {
        var vm = new ProductListViewModel(_mockProductService.Object, _mockCategoryService.Object);

        Assert.Equal(10, vm.PageSize);
    }

    [Fact]
    public void DefaultPageIndex_ShouldBe1()
    {
        var vm = new ProductListViewModel(_mockProductService.Object, _mockCategoryService.Object);

        Assert.Equal(1, vm.PageIndex);
    }

    [Fact]
    public void ValidityDisplay_ShouldShowCorrectUnit()
    {
        var item1 = new ProductItemViewModel { ValidityPeriod = 2, ValidityPeriodType = ValidityPeriodType.Year };
        Assert.Equal("2 年", item1.ValidityDisplay);

        var item2 = new ProductItemViewModel { ValidityPeriod = 6, ValidityPeriodType = ValidityPeriodType.Month };
        Assert.Equal("6 月", item2.ValidityDisplay);

        var item3 = new ProductItemViewModel { ValidityPeriod = 30, ValidityPeriodType = ValidityPeriodType.Day };
        Assert.Equal("30 天", item3.ValidityDisplay);
    }

    [Fact]
    public void QueryConditions_ShouldHaveDefaultValues()
    {
        var vm = new ProductListViewModel(_mockProductService.Object, _mockCategoryService.Object);

        Assert.Equal(string.Empty, vm.QueryName);
        Assert.Equal(string.Empty, vm.QueryCode);
        Assert.Null(vm.QueryCategoryId);
        Assert.Null(vm.QueryIsActive);
    }

    [Fact]
    public void ProductItemViewModel_ShouldMapAllProperties()
    {
        var productId = Guid.NewGuid();
        var item = new ProductItemViewModel
        {
            Id = productId,
            Name = "测试产品",
            Code = "TEST-001",
            CategoryId = Guid.NewGuid(),
            CategoryName = "分类A",
            Spec = "100g",
            Model = "M1",
            Unit = "盒",
            ValidityPeriod = 2,
            ValidityPeriodType = ValidityPeriodType.Year,
            RecipePath = "/recipes/test.sol",
            Description = "测试描述",
            IsActive = true
        };

        Assert.Equal(productId, item.Id);
        Assert.Equal("测试产品", item.Name);
        Assert.Equal("TEST-001", item.Code);
        Assert.Equal("分类A", item.CategoryName);
        Assert.Equal("100g", item.Spec);
        Assert.Equal("M1", item.Model);
        Assert.Equal("盒", item.Unit);
        Assert.Equal(2, item.ValidityPeriod);
        Assert.Equal(ValidityPeriodType.Year, item.ValidityPeriodType);
        Assert.Equal("/recipes/test.sol", item.RecipePath);
        Assert.Equal("测试描述", item.Description);
        Assert.True(item.IsActive);
        Assert.Equal("2 年", item.ValidityDisplay);
    }

    [Fact]
    public void CategoryTreeItemViewModel_ShouldHoldCorrectProperties()
    {
        var id = Guid.NewGuid();
        var item = new CategoryTreeItemViewModel
        {
            Id = id,
            Name = "测试",
            Level = 2
        };

        Assert.Equal(id, item.Id);
        Assert.Equal("测试", item.Name);
        Assert.Equal(2, item.Level);
    }
}