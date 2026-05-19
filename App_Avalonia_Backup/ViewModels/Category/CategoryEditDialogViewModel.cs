using System;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using XcmTriple.App.ViewModels.Common;
using XcmTriple.Core.DTOs.Product;
using XcmTriple.Core.Interfaces;
using XcmTriple.Services;

namespace XcmTriple.App.ViewModels.Category;

public partial class CategoryEditDialogViewModel : ViewModelBase
{
    private readonly ICategoryService _categoryService;
    private readonly Guid? _editingId;
    private readonly Guid? _parentId;

    public CategoryEditDialogViewModel() : this(null, null, new CategoryService())
    {
    }

    public CategoryEditDialogViewModel(Guid? editingId, Guid? parentId, ICategoryService categoryService)
    {
        _editingId = editingId;
        _parentId = parentId;
        _categoryService = categoryService;

        IsEditing = editingId.HasValue;
        Title = IsEditing ? "编辑分类" : (parentId.HasValue ? "新增子分类" : "新增分类");

        SaveCommand = new RelayCommand(async () => await SaveAsync());
        CancelCommand = new RelayCommand(() => OnCancel?.Invoke());

        if (IsEditing)
            _ = LoadCategoryAsync();
        else if (parentId.HasValue)
            _ = LoadParentInfoAsync();
    }

    [ObservableProperty]
    private string _title = "新增分类";

    [ObservableProperty]
    private bool _isEditing;

    [ObservableProperty]
    private string _name = string.Empty;

    [ObservableProperty]
    private string _code = string.Empty;

    [ObservableProperty]
    private string _parentName = string.Empty;

    [ObservableProperty]
    private int _sortOrder;

    [ObservableProperty]
    private bool _isActive = true;

    [ObservableProperty]
    private string _errorMessage = string.Empty;

    public RelayCommand SaveCommand { get; }
    public RelayCommand CancelCommand { get; }

    public event Action? OnSave;
    public event Action? OnCancel;

    private async System.Threading.Tasks.Task LoadParentInfoAsync()
    {
        if (!_parentId.HasValue) return;

        var parent = await _categoryService.GetByIdAsync(_parentId.Value);
        if (parent != null)
        {
            ParentName = parent.Name;
        }
    }

    private async System.Threading.Tasks.Task LoadCategoryAsync()
    {
        if (!_editingId.HasValue) return;

        var category = await _categoryService.GetByIdAsync(_editingId.Value);
        if (category == null) return;

        Name = category.Name;
        Code = category.Code;
        ParentName = category.ParentName;
        SortOrder = category.SortOrder;
        IsActive = category.IsActive;
    }

    private async System.Threading.Tasks.Task SaveAsync()
    {
        if (string.IsNullOrWhiteSpace(Name))
        {
            ErrorMessage = "分类名称不能为空";
            return;
        }

        if (string.IsNullOrWhiteSpace(Code))
        {
            ErrorMessage = "分类编码不能为空";
            return;
        }

        ErrorMessage = string.Empty;

        if (IsEditing && _editingId.HasValue)
        {
            var request = new UpdateCategoryRequest
            {
                Name = Name,
                SortOrder = SortOrder,
                IsActive = IsActive
            };
            await _categoryService.UpdateAsync(_editingId.Value, request);
        }
        else
        {
            var request = new CreateCategoryRequest
            {
                Name = Name,
                Code = Code,
                ParentId = _parentId,
                SortOrder = SortOrder,
                IsActive = IsActive
            };
            await _categoryService.CreateAsync(request);
        }

        OnSave?.Invoke();
    }
}