using System;
using System.Collections.ObjectModel;
using System.Linq;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using XcmTriple.App.ViewModels.Common;
using XcmTriple.Core.DTOs.Common;
using XcmTriple.Core.DTOs;
using XcmTriple.Core.DTOs.Product;
using XcmTriple.Core.Interfaces;

namespace XcmTriple.App.ViewModels.Task;

public partial class TaskEditDialogViewModel : ViewModelBase
{
    private readonly IDetectionTaskService _taskService;
    private readonly IProductService _productService;

    public TaskEditDialogViewModel(IDetectionTaskService taskService, IProductService productService)
    {
        _taskService = taskService;
        _productService = productService;

        SaveCommand = new RelayCommand(async () => await SaveAsync(), () => CanSave());
        CancelCommand = new RelayCommand(Cancel);

        _ = InitForCreateAsync();
    }

    [ObservableProperty]
    private Guid _taskId;

    [ObservableProperty]
    private string _name = string.Empty;

    [ObservableProperty]
    private Guid _productId;

    [ObservableProperty]
    private DateTime _plannedStartTime = DateTime.Now;

    [ObservableProperty]
    private int _totalCount;

    [ObservableProperty]
    private bool _isEditMode;

    [ObservableProperty]
    private ObservableCollection<ProductItemViewModel> _products = new();

    [ObservableProperty]
    private ProductItemViewModel? _selectedProduct;

    [ObservableProperty]
    private string? _errorMessage;

    public string Title => IsEditMode ? "编辑任务" : "新建任务";

    public IRelayCommand SaveCommand { get; }
    public IRelayCommand CancelCommand { get; }

    public event EventHandler? RequestClose;

    public async System.Threading.Tasks.Task InitForCreateAsync()
    {
        IsEditMode = false;
        TaskId = Guid.Empty;
        Name = string.Empty;
        ProductId = Guid.Empty;
        PlannedStartTime = DateTime.Now;
        TotalCount = 0;
        ErrorMessage = null;

        await LoadProductsAsync();
    }

    public async System.Threading.Tasks.Task InitForEditAsync(Guid taskId)
    {
        IsEditMode = true;
        TaskId = taskId;

        await LoadProductsAsync();

        var task = await _taskService.GetByIdAsync(taskId);
        if (task != null)
        {
            Name = task.Name;
            ProductId = task.ProductId;
            PlannedStartTime = task.PlannedStartTime;
            TotalCount = task.TotalCount;
            SelectedProduct = Products.FirstOrDefault(p => p.Id == task.ProductId);
        }
    }

    private async System.Threading.Tasks.Task LoadProductsAsync()
    {
        var response = await _productService.GetAllAsync(new ProductQueryRequest { PageIndex = 1, PageSize = 1000 });
        Products = new ObservableCollection<ProductItemViewModel>(
            response.Items.Select(p => new ProductItemViewModel
            {
                Id = p.Id,
                Name = p.Name,
                Code = p.Code
            })
        );
    }

    private bool CanSave()
    {
        return !string.IsNullOrWhiteSpace(Name)
            && ProductId != Guid.Empty
            && TotalCount > 0;
    }

    private async System.Threading.Tasks.Task SaveAsync()
    {
        try
        {
            ErrorMessage = null;

            if (IsEditMode)
            {
                await _taskService.UpdateAsync(TaskId, new UpdateDetectionTaskRequest
                {
                    Name = Name,
                    ProductId = ProductId,
                    PlannedStartTime = PlannedStartTime
                });
            }
            else
            {
                var request = new CreateDetectionTaskRequest
                {
                    Name = Name,
                    ProductId = ProductId,
                    PlannedStartTime = PlannedStartTime
                };
                await _taskService.CreateAsync(request);
            }

            RequestClose?.Invoke(this, EventArgs.Empty);
        }
        catch (Exception ex)
        {
            ErrorMessage = ex.Message;
        }
    }

    private void Cancel()
    {
        RequestClose?.Invoke(this, EventArgs.Empty);
    }

    partial void OnSelectedProductChanged(ProductItemViewModel? value)
    {
        if (value != null)
        {
            ProductId = value.Id;
        }
    }
}

public class ProductItemViewModel : ViewModelBase
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Code { get; set; } = string.Empty;
}