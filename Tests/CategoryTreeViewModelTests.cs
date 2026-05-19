using System;
using Xunit;
using XcmTriple.App.ViewModels.Category;

namespace XcmTriple.Tests;

public class CategoryTreeViewModelTests
{
    [Fact]
    public void CategoryTreeItemViewModel_ShouldHoldCorrectProperties()
    {
        var id = Guid.NewGuid();
        var item = new CategoryTreeItemViewModel
        {
            Id = id,
            Name = "测试",
            Code = "T",
            Level = 2,
            SortOrder = 3,
            IsActive = true
        };

        Assert.Equal(id, item.Id);
        Assert.Equal("测试", item.Name);
        Assert.Equal("T", item.Code);
        Assert.Equal(2, item.Level);
        Assert.Equal(3, item.SortOrder);
        Assert.True(item.IsActive);
    }

    [Fact]
    public void CategoryDetailViewModel_ShouldHoldCorrectProperties()
    {
        var id = Guid.NewGuid();
        var parentId = Guid.NewGuid();
        var now = DateTime.UtcNow;

        var detail = new CategoryDetailViewModel
        {
            Id = id,
            Name = "子分类",
            Code = "CHILD",
            ParentId = parentId,
            ParentName = "父分类",
            Level = 2,
            SortOrder = 1,
            IsActive = true,
            CreatedByName = "user1",
            CreatedAt = now
        };

        Assert.Equal(id, detail.Id);
        Assert.Equal("子分类", detail.Name);
        Assert.Equal("CHILD", detail.Code);
        Assert.Equal(parentId, detail.ParentId);
        Assert.Equal("父分类", detail.ParentName);
        Assert.Equal(2, detail.Level);
        Assert.Equal(1, detail.SortOrder);
        Assert.True(detail.IsActive);
        Assert.Equal("user1", detail.CreatedByName);
        Assert.Equal(now, detail.CreatedAt);
    }
}