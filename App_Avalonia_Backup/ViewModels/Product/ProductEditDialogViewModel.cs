using System;
using System.Collections.ObjectModel;
using System.Linq;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using XcmTriple.App.ViewModels.Common;
using XcmTriple.Core.DTOs.Product;
using XcmTriple.Core.Enums;
using XcmTriple.Core.Interfaces;
using XcmTriple.Services;

namespace XcmTriple.App.ViewModels.Product;

public partial class ProductEditDialogViewModel : ViewModelBase
{
    private readonly IProductService _productService;
    private readonly ICategoryService _categoryService;
    private readonly Guid? _editingId;

    public ProductEditDialogViewModel() : this(null, new ProductService(), new CategoryService())
    {
    }

    public ProductEditDialogViewModel(Guid? editingId, IProductService productService, ICategoryService categoryService)
    {
        _editingId = editingId;
        _productService = productService;
        _categoryService = categoryService;

        IsEditing = editingId.HasValue;
        Title = IsEditing ? "编辑产品" : "新增产品";

        ValidityPeriodTypeOptions = new ObservableCollection<ValidityPeriodTypeItem>
        {
            new() { Value = ValidityPeriodType.Year, Display = "年" },
            new() { Value = ValidityPeriodType.Month, Display = "月" },
            new() { Value = ValidityPeriodType.Day, Display = "天" }
        };

        SaveCommand = new RelayCommand(async () => await SaveAsync());
        CancelCommand = new RelayCommand(() => OnCancel?.Invoke());

        _ = LoadCategoriesAsync();

        if (IsEditing)
            _ = LoadProductAsync();
    }

    [ObservableProperty]
    private string _title = "新增产品";

    [ObservableProperty]
    private bool _isEditing;

    // 表单字段
    [ObservableProperty]
    private string _name = string.Empty;

    [ObservableProperty]
    private string _code = string.Empty;

    [ObservableProperty]
    private Guid? _categoryId;

    [ObservableProperty]
    private string _spec = string.Empty;

    [ObservableProperty]
    private string _model = string.Empty;

    [ObservableProperty]
    private string _unit = string.Empty;

    [ObservableProperty]
    private int _validityPeriod;

    [ObservableProperty]
    private ValidityPeriodType _validityPeriodType = ValidityPeriodType.Year;

    [ObservableProperty]
    private string _recipePath = string.Empty;

    [ObservableProperty]
    private string _description = string.Empty;

    [ObservableProperty]
    private bool _isActive = true;

    [ObservableProperty]
    private string _errorMessage = string.Empty;

    public ObservableCollection<ValidityPeriodTypeItem> ValidityPeriodTypeOptions { get; }

    public ObservableCollection<CategoryTreeItemViewModel> CategoryTree { get; set; } = new();

    public RelayCommand SaveCommand { get; }
    public RelayCommand CancelCommand { get; }

    public event Action? OnSave;
    public event Action? OnCancel;

    private async System.Threading.Tasks.Task LoadCategoriesAsync()
    {
        var tree = await _categoryService.GetTreeAsync();
        CategoryTree = new ObservableCollection<CategoryTreeItemViewModel>(
            tree.Select(t => new CategoryTreeItemViewModel
            {
                Id = t.Id,
                Name = t.Name,
                Level = t.Level,
                Children = new ObservableCollection<CategoryTreeItemViewModel>(
                    t.Children.Select(BuildChildren).ToList()
                )
            })
        );
    }

    private CategoryTreeItemViewModel BuildChildren(CategoryTreeDto dto) => new()
    {
        Id = dto.Id,
        Name = dto.Name,
        Level = dto.Level,
        Children = new ObservableCollection<CategoryTreeItemViewModel>(
            dto.Children.Select(BuildChildren).ToList()
        )
    };

    private async System.Threading.Tasks.Task LoadProductAsync()
    {
        if (!_editingId.HasValue) return;

        var product = await _productService.GetByIdAsync(_editingId.Value);
        if (product == null) return;

        Name = product.Name;
        Code = product.Code;
        CategoryId = product.CategoryId;
        Spec = product.Spec;
        Model = product.Model;
        Unit = product.Unit;
        ValidityPeriod = product.ValidityPeriod;
        ValidityPeriodType = product.ValidityPeriodType;
        RecipePath = product.RecipePath;
        Description = product.Description ?? string.Empty;
        IsActive = product.IsActive;
    }

    private async System.Threading.Tasks.Task SaveAsync()
    {
        if (string.IsNullOrWhiteSpace(Name))
        {
            ErrorMessage = "产品名称不能为空";
            return;
        }

        if (string.IsNullOrWhiteSpace(Code))
        {
            ErrorMessage = "产品代码不能为空";
            return;
        }

        ErrorMessage = string.Empty;

        if (IsEditing && _editingId.HasValue)
        {
            var request = new UpdateProductRequest
            {
                Name = Name,
                CategoryId = CategoryId,
                Spec = Spec,
                Model = Model,
                Unit = Unit,
                ValidityPeriod = ValidityPeriod,
                ValidityPeriodType = ValidityPeriodType,
                RecipePath = RecipePath,
                Description = Description,
                IsActive = IsActive
            };
            await _productService.UpdateAsync(_editingId.Value, request);
        }
        else
        {
            var request = new CreateProductRequest
            {
                Name = Name,
                Code = Code,
                CategoryId = CategoryId,
                Spec = Spec,
                Model = Model,
                Unit = Unit,
                ValidityPeriod = ValidityPeriod,
                ValidityPeriodType = ValidityPeriodType,
                RecipePath = RecipePath,
                Description = Description,
                IsActive = IsActive
            };
            await _productService.CreateAsync(request);
        }

        OnSave?.Invoke();
    }
}

public class ValidityPeriodTypeItem
{
    public ValidityPeriodType Value { get; set; }
    public string Display { get; set; } = string.Empty;
}