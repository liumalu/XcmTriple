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

public partial class ProductListViewModel : ViewModelBase
{
    private readonly IProductService _productService;
    private readonly ICategoryService _categoryService;

    public ProductListViewModel() : this(new ProductService(), new CategoryService())
    {
    }

    public ProductListViewModel(IProductService productService, ICategoryService categoryService)
    {
        _productService = productService;
        _categoryService = categoryService;

        RefreshCommand = new RelayCommand(async () => await LoadProductsAsync());
        SearchCommand = new RelayCommand(async () => await LoadProductsAsync());
        ResetCommand = new RelayCommand(ResetQuery);
        AddCommand = new RelayCommand(() => ShowAddDialog());
        EditCommand = new RelayCommand(() => ShowEditDialog(), () => SelectedProduct != null);
        DeleteCommand = new RelayCommand(async () => await DeleteProductAsync(), () => SelectedProduct != null);
        ExportCommand = new RelayCommand(async () => await ExportAsync());
        ImportCommand = new RelayCommand(async () => await ImportAsync());

        PageSizeOptions = new ObservableCollection<int> { 10, 20, 50, 100 };

        _ = LoadCategoriesAsync();
        _ = LoadProductsAsync();
    }

    // 查询条件
    [ObservableProperty]
    private string _queryName = string.Empty;

    [ObservableProperty]
    private string _queryCode = string.Empty;

    [ObservableProperty]
    private Guid? _queryCategoryId;

    [ObservableProperty]
    private bool? _queryIsActive;

    [ObservableProperty]
    private bool _isQueryExpanded = true;

    // 列表数据
    [ObservableProperty]
    private ObservableCollection<ProductItemViewModel> _products = new();

    [ObservableProperty]
    private ProductItemViewModel? _selectedProduct;

    [ObservableProperty]
    private bool _isLoading;

    // 分页
    [ObservableProperty]
    private int _pageIndex = 1;

    [ObservableProperty]
    private int _pageSize = 10;

    [ObservableProperty]
    private int _totalCount;

    [ObservableProperty]
    private int _totalPages;

    public ObservableCollection<int> PageSizeOptions { get; }

    public RelayCommand RefreshCommand { get; }
    public RelayCommand SearchCommand { get; }
    public RelayCommand ResetCommand { get; }
    public RelayCommand AddCommand { get; }
    public RelayCommand EditCommand { get; }
    public RelayCommand DeleteCommand { get; }
    public RelayCommand ExportCommand { get; }
    public RelayCommand ImportCommand { get; }

    // 分类树
    [ObservableProperty]
    private ObservableCollection<CategoryTreeItemViewModel> _categoryTree = new();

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
                    t.Children.Select(BuildTreeChildren).ToList()
                )
            })
        );
    }

    private CategoryTreeItemViewModel BuildTreeChildren(CategoryTreeDto dto) => new()
    {
        Id = dto.Id,
        Name = dto.Name,
        Level = dto.Level,
        Children = new ObservableCollection<CategoryTreeItemViewModel>(
            dto.Children.Select(BuildTreeChildren).ToList()
        )
    };

    private async System.Threading.Tasks.Task LoadProductsAsync()
    {
        IsLoading = true;
        try
        {
            var request = new ProductQueryRequest
            {
                Name = QueryName,
                Code = QueryCode,
                CategoryId = QueryCategoryId,
                IsActive = QueryIsActive,
                PageIndex = PageIndex,
                PageSize = PageSize
            };

            var response = await _productService.GetAllAsync(request);
            Products = new ObservableCollection<ProductItemViewModel>(
                response.Items.Select(p => new ProductItemViewModel
                {
                    Id = p.Id,
                    Name = p.Name,
                    Code = p.Code,
                    CategoryId = p.CategoryId,
                    CategoryName = p.CategoryName,
                    Spec = p.Spec,
                    Model = p.Model,
                    Unit = p.Unit,
                    ValidityPeriod = p.ValidityPeriod,
                    ValidityPeriodType = p.ValidityPeriodType,
                    RecipePath = p.RecipePath,
                    Description = p.Description ?? string.Empty,
                    IsActive = p.IsActive
                })
            );

            TotalCount = response.TotalCount;
            TotalPages = (int)Math.Ceiling((double)response.TotalCount / response.PageSize);
        }
        finally
        {
            IsLoading = false;
        }
    }

    private void ResetQuery()
    {
        QueryName = string.Empty;
        QueryCode = string.Empty;
        QueryCategoryId = null;
        QueryIsActive = null;
        PageIndex = 1;
    }

    private void ShowAddDialog()
    {
        // TODO: 打开新增弹窗
    }

    private void ShowEditDialog()
    {
        // TODO: 打开编辑弹窗
    }

    private async System.Threading.Tasks.Task DeleteProductAsync()
    {
        if (SelectedProduct == null) return;
        await _productService.DeleteAsync(SelectedProduct.Id);
        await LoadProductsAsync();
    }

    private async System.Threading.Tasks.Task ExportAsync()
    {
        var request = new ProductQueryRequest
        {
            Name = QueryName,
            Code = QueryCode,
            CategoryId = QueryCategoryId,
            IsActive = QueryIsActive
        };
        var data = await _productService.ExportAsync(request);
        // TODO: 保存文件
    }

    private async System.Threading.Tasks.Task ImportAsync()
    {
        // TODO: 选择文件并导入
    }

    partial void OnPageIndexChanged(int value)
    {
        _ = LoadProductsAsync();
    }

    partial void OnPageSizeChanged(int value)
    {
        PageIndex = 1;
        _ = LoadProductsAsync();
    }
}

public class ProductItemViewModel : ViewModelBase
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Code { get; set; } = string.Empty;
    public Guid? CategoryId { get; set; }
    public string CategoryName { get; set; } = string.Empty;
    public string Spec { get; set; } = string.Empty;
    public string Model { get; set; } = string.Empty;
    public string Unit { get; set; } = string.Empty;
    public int ValidityPeriod { get; set; }
    public ValidityPeriodType ValidityPeriodType { get; set; }
    public string RecipePath { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public bool IsActive { get; set; }

    public string ValidityDisplay => $"{ValidityPeriod} {GetPeriodUnit()}";

    private string GetPeriodUnit() => ValidityPeriodType switch
    {
        ValidityPeriodType.Year => "年",
        ValidityPeriodType.Month => "月",
        ValidityPeriodType.Day => "天",
        _ => "年"
    };
}

public class CategoryTreeItemViewModel : ViewModelBase
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public int Level { get; set; }
    public ObservableCollection<CategoryTreeItemViewModel> Children { get; set; } = new();
}