using System;
using System.Collections.ObjectModel;
using System.Linq;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using XcmTriple.App.ViewModels.Common;
using XcmTriple.Core.DTOs.Product;
using XcmTriple.Core.Interfaces;
using XcmTriple.Services;

namespace XcmTriple.App.ViewModels.Category;

public partial class CategoryTreeViewModel : ViewModelBase
{
    private readonly ICategoryService _categoryService;

    public CategoryTreeViewModel() : this(new CategoryService())
    {
    }

    public CategoryTreeViewModel(ICategoryService categoryService)
    {
        _categoryService = categoryService;

        RefreshCommand = new RelayCommand(async () => await LoadTreeAsync());
        AddChildCommand = new RelayCommand(() => ShowAddDialog(), () => SelectedCategory != null);
        EditCommand = new RelayCommand(() => ShowEditDialog(), () => SelectedCategory != null);
        DeleteCommand = new RelayCommand(async () => await DeleteCategoryAsync(), () => SelectedCategory != null);

        _ = LoadTreeAsync();
    }

    [ObservableProperty]
    private ObservableCollection<CategoryTreeItemViewModel> _categories = new();

    [ObservableProperty]
    private CategoryTreeItemViewModel? _selectedCategory;

    [ObservableProperty]
    private CategoryDetailViewModel? _selectedCategoryDetail;

    [ObservableProperty]
    private bool _isLoading;

    public RelayCommand RefreshCommand { get; }
    public RelayCommand AddChildCommand { get; }
    public RelayCommand EditCommand { get; }
    public RelayCommand DeleteCommand { get; }

    private async System.Threading.Tasks.Task LoadTreeAsync()
    {
        IsLoading = true;
        try
        {
            var tree = await _categoryService.GetTreeAsync();
            Categories = new ObservableCollection<CategoryTreeItemViewModel>(
                tree.Select(t => new CategoryTreeItemViewModel
                {
                    Id = t.Id,
                    Name = t.Name,
                    Code = t.Code,
                    Level = t.Level,
                    SortOrder = t.SortOrder,
                    IsActive = t.IsActive,
                    Children = new ObservableCollection<CategoryTreeItemViewModel>(
                        t.Children.Select(BuildChildren).ToList()
                    )
                })
            );
        }
        finally
        {
            IsLoading = false;
        }
    }

    private CategoryTreeItemViewModel BuildChildren(CategoryTreeDto dto) => new()
    {
        Id = dto.Id,
        Name = dto.Name,
        Code = dto.Code,
        Level = dto.Level,
        SortOrder = dto.SortOrder,
        IsActive = dto.IsActive,
        Children = new ObservableCollection<CategoryTreeItemViewModel>(
            dto.Children.Select(BuildChildren).ToList()
        )
    };

    partial void OnSelectedCategoryChanged(CategoryTreeItemViewModel? value)
    {
        if (value == null)
        {
            SelectedCategoryDetail = null;
            return;
        }

        _ = LoadCategoryDetailAsync(value.Id);
    }

    private async System.Threading.Tasks.Task LoadCategoryDetailAsync(Guid id)
    {
        var dto = await _categoryService.GetByIdAsync(id);
        if (dto == null) return;

        SelectedCategoryDetail = new CategoryDetailViewModel
        {
            Id = dto.Id,
            Name = dto.Name,
            Code = dto.Code,
            ParentId = dto.ParentId,
            ParentName = dto.ParentName,
            Level = dto.Level,
            SortOrder = dto.SortOrder,
            IsActive = dto.IsActive,
            CreatedByName = dto.CreatedByName,
            CreatedAt = dto.CreatedAt
        };
    }

    private void ShowAddDialog()
    {
        // TODO: 打开新增子分类弹窗
    }

    private void ShowEditDialog()
    {
        // TODO: 打开编辑弹窗
    }

    private async System.Threading.Tasks.Task DeleteCategoryAsync()
    {
        if (SelectedCategory == null) return;

        try
        {
            await _categoryService.DeleteAsync(SelectedCategory.Id);
            await LoadTreeAsync();
        }
        catch (Exception ex)
        {
            // TODO: 显示错误消息
        }
    }
}

public partial class CategoryTreeItemViewModel : ViewModelBase
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Code { get; set; } = string.Empty;
    public int Level { get; set; }
    public int SortOrder { get; set; }
    public bool IsActive { get; set; }
    public ObservableCollection<CategoryTreeItemViewModel> Children { get; set; } = new();
}

public class CategoryDetailViewModel
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Code { get; set; } = string.Empty;
    public Guid? ParentId { get; set; }
    public string ParentName { get; set; } = string.Empty;
    public int Level { get; set; }
    public int SortOrder { get; set; }
    public bool IsActive { get; set; }
    public string CreatedByName { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
}