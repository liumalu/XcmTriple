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

public partial class TaskListViewModel : ViewModelBase
{
    private readonly IDetectionTaskService _taskService;
    private readonly IProductService _productService;

    public TaskListViewModel(IDetectionTaskService taskService, IProductService productService)
    {
        _taskService = taskService;
        _productService = productService;

        PageSizeOptions = new ObservableCollection<int> { 10, 20, 50, 100 };

        SearchCommand = new RelayCommand(async () => await LoadTasksAsync());
        ResetCommand = new RelayCommand(ResetQuery);
        AddCommand = new RelayCommand(() => ShowAddDialog());
        SubmitAuditCommand = new RelayCommand(async () => await SubmitAuditAsync(), () => CanSubmitAudit());
        ApproveCommand = new RelayCommand(async () => await ApproveAsync(), () => CanApprove());
        RejectCommand = new RelayCommand(async () => await RejectAsync(), () => CanReject());
        StartCommand = new RelayCommand(async () => await StartAsync(), () => CanStart());
        StopCommand = new RelayCommand(async () => await StopAsync(), () => CanStop());
        DeleteCommand = new RelayCommand(async () => await DeleteAsync(), () => SelectedTask != null);

        _ = LoadProductsAsync();
        _ = LoadTasksAsync();
    }

    // Query conditions
    [ObservableProperty]
    private string _queryName = string.Empty;

    [ObservableProperty]
    private Guid? _queryProductId;

    [ObservableProperty]
    private XcmTriple.Core.Enums.TaskStatus? _queryStatus;

    [ObservableProperty]
    private DateTime? _queryStartDate;

    [ObservableProperty]
    private DateTime? _queryEndDate;

    [ObservableProperty]
    private bool _isQueryExpanded = true;

    // List data
    [ObservableProperty]
    private ObservableCollection<DetectionTaskItemViewModel> _tasks = new();

    [ObservableProperty]
    private DetectionTaskItemViewModel? _selectedTask;

    [ObservableProperty]
    private bool _isLoading;

    // Products for dropdown
    [ObservableProperty]
    private ObservableCollection<TaskProductItemViewModel> _products = new();

    // Pagination
    [ObservableProperty]
    private int _pageIndex = 1;

    [ObservableProperty]
    private int _pageSize = 10;

    [ObservableProperty]
    private int _totalCount;

    [ObservableProperty]
    private int _totalPages;

    public ObservableCollection<int> PageSizeOptions { get; }

    // Status options for dropdown
    public ObservableCollection<XcmTriple.Core.Enums.TaskStatus?> StatusOptions { get; } = new()
    {
        null, // All
        XcmTriple.Core.Enums.TaskStatus.Created,
        XcmTriple.Core.Enums.TaskStatus.Auditing,
        XcmTriple.Core.Enums.TaskStatus.Running,
        XcmTriple.Core.Enums.TaskStatus.Paused,
        XcmTriple.Core.Enums.TaskStatus.Completed
    };

    public IRelayCommand SearchCommand { get; }
    public IRelayCommand ResetCommand { get; }
    public IRelayCommand AddCommand { get; }
    public IRelayCommand SubmitAuditCommand { get; }
    public IRelayCommand ApproveCommand { get; }
    public IRelayCommand RejectCommand { get; }
    public IRelayCommand StartCommand { get; }
    public IRelayCommand StopCommand { get; }
    public IRelayCommand DeleteCommand { get; }

    private async System.Threading.Tasks.Task LoadProductsAsync()
    {
        var response = await _productService.GetAllAsync(new ProductQueryRequest { PageIndex = 1, PageSize = 1000 });
        Products = new ObservableCollection<TaskProductItemViewModel>(
            response.Items.Select(p => new TaskProductItemViewModel
            {
                Id = p.Id,
                Name = p.Name,
                Code = p.Code
            })
        );
    }

    public async System.Threading.Tasks.Task LoadTasksAsync()
    {
        IsLoading = true;
        try
        {
            var request = new DetectionTaskQueryRequest
            {
                Name = QueryName,
                ProductId = QueryProductId,
                Status = QueryStatus,
                StartDate = QueryStartDate,
                EndDate = QueryEndDate,
                PageIndex = PageIndex,
                PageSize = PageSize
            };

            var response = await _taskService.GetAllAsync(request);
            Tasks = new ObservableCollection<DetectionTaskItemViewModel>(
                response.Items.Select(t => new DetectionTaskItemViewModel
                {
                    Id = t.Id,
                    Name = t.Name,
                    ProductId = t.ProductId,
                    ProductName = t.ProductName,
                    Status = t.Status,
                    PlannedStartTime = t.PlannedStartTime,
                    ActualStartTime = t.ActualStartTime,
                    TotalCount = t.TotalCount,
                    OkCount = t.OkCount,
                    NgCount = t.NgCount,
                    PassRate = t.TotalCount > 0 ? (double)t.OkCount / t.TotalCount * 100 : 0,
                    CreatedAt = t.CreatedAt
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
        QueryProductId = null;
        QueryStatus = null;
        QueryStartDate = null;
        QueryEndDate = null;
        PageIndex = 1;
    }

    private void ShowAddDialog()
    {
        var editVm = new TaskEditDialogViewModel(_taskService, _productService);
        var dialog = new XcmTriple.App.Views.Task.TaskEditDialog { DataContext = editVm };

        editVm.RequestClose += (s, e) =>
        {
            dialog.Close();
        };

        editVm.InitForCreateAsync();
        dialog.Show();
        _ = LoadTasksAsync();
    }

    private bool CanSubmitAudit() => SelectedTask?.Status == XcmTriple.Core.Enums.TaskStatus.Created.ToString();
    private bool CanApprove() => SelectedTask?.Status == XcmTriple.Core.Enums.TaskStatus.Auditing.ToString();
    private bool CanReject() => SelectedTask?.Status == XcmTriple.Core.Enums.TaskStatus.Auditing.ToString();
    private bool CanStart() => SelectedTask?.Status == XcmTriple.Core.Enums.TaskStatus.Completed.ToString();
    private bool CanStop() => SelectedTask?.Status == XcmTriple.Core.Enums.TaskStatus.Running.ToString();

    private async System.Threading.Tasks.Task SubmitAuditAsync()
    {
        if (SelectedTask == null) return;
        await _taskService.SubmitForAuditAsync(SelectedTask.Id, Guid.Empty, "Operator");
        await LoadTasksAsync();
    }

    private async System.Threading.Tasks.Task ApproveAsync()
    {
        if (SelectedTask == null) return;
        await _taskService.ApproveAsync(SelectedTask.Id, Guid.Empty, "Auditor");
        await LoadTasksAsync();
    }

    private async System.Threading.Tasks.Task RejectAsync()
    {
        if (SelectedTask == null) return;
        await _taskService.RejectAsync(SelectedTask.Id, Guid.Empty, "Auditor");
        await LoadTasksAsync();
    }

    private async System.Threading.Tasks.Task StartAsync()
    {
        if (SelectedTask == null) return;
        await _taskService.StartAsync(SelectedTask.Id);
        await LoadTasksAsync();
    }

    private async System.Threading.Tasks.Task StopAsync()
    {
        if (SelectedTask == null) return;
        await _taskService.PauseAsync(SelectedTask.Id);
        await LoadTasksAsync();
    }

    private async System.Threading.Tasks.Task DeleteAsync()
    {
        if (SelectedTask == null) return;
        await _taskService.DeleteAsync(SelectedTask.Id);
        await LoadTasksAsync();
    }

    partial void OnPageIndexChanged(int value)
    {
        _ = LoadTasksAsync();
    }

    partial void OnPageSizeChanged(int value)
    {
        PageIndex = 1;
        _ = LoadTasksAsync();
    }
}

public partial class DetectionTaskItemViewModel : ViewModelBase
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public Guid ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public DateTime PlannedStartTime { get; set; }
    public DateTime? ActualStartTime { get; set; }
    public int TotalCount { get; set; }
    public int OkCount { get; set; }
    public int NgCount { get; set; }
    public double PassRate { get; set; }
    public DateTime CreatedAt { get; set; }

    public string StatusDisplay => Status;
}

public class TaskProductItemViewModel : ViewModelBase
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Code { get; set; } = string.Empty;
}

// Query request with task-specific filters
public class DetectionTaskQueryRequest : PagedRequest
{
    public string? Name { get; set; }
    public Guid? ProductId { get; set; }
    public XcmTriple.Core.Enums.TaskStatus? Status { get; set; }
    public DateTime? StartDate { get; set; }
    public DateTime? EndDate { get; set; }
}