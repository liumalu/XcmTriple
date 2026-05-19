using System;
using System.Collections.ObjectModel;
using System.Linq;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using XcmTriple.App.ViewModels.Common;
using XcmTriple.Core.DTOs.Product;
using XcmTriple.Core.Interfaces;
using XcmTriple.Services;
using XcmTriple.Services.DetectionEngine;

namespace XcmTriple.App.ViewModels.Statistics;

public partial class StatisticsViewModel : ViewModelBase
{
    private readonly IDetectionStatisticsService _statisticsService;
    private readonly IProductService _productService;

    [ObservableProperty] private ObservableCollection<StatisticsGroupItem> _groups = new();
    [ObservableProperty] private ObservableCollection<NgReasonItem> _ngReasons = new();
    [ObservableProperty] private ObservableCollection<SelectOption> _taskOptions = new();
    [ObservableProperty] private ObservableCollection<SelectOption> _productOptions = new();

    [ObservableProperty] private string? _filterTaskId;
    [ObservableProperty] private string? _filterProductId;
    [ObservableProperty] private SelectOption? _selectedTaskOption;
    [ObservableProperty] private SelectOption? _selectedProductOption;
    [ObservableProperty] private string _filterOperatorName = string.Empty;
    [ObservableProperty] private DateTime? _startTime;
    [ObservableProperty] private DateTime? _endTime;
    [ObservableProperty] private string _groupBy = "Day";
    [ObservableProperty] private int _totalCount;
    [ObservableProperty] private int _okCount;
    [ObservableProperty] private int _ngCount;
    [ObservableProperty] private string _passRate = "0%";
    [ObservableProperty] private bool _isLoading;

    [ObservableProperty] private int _groupByIndex; // 0=Day, 1=Task, 2=Product

    public RelayCommand SearchCommand { get; }
    public RelayCommand ExportCommand { get; }
    public RelayCommand ClearFilterCommand { get; }

    public StatisticsViewModel() : this(new DetectionStatisticsService(), new ProductService())
    {
    }

    public StatisticsViewModel(IDetectionStatisticsService statisticsService, IProductService productService)
    {
        _statisticsService = statisticsService;
        _productService = productService;

        SearchCommand = new RelayCommand(async () => await SearchAsync());
        ExportCommand = new RelayCommand(async () => await ExportAsync());
        ClearFilterCommand = new RelayCommand(ClearFilters);

        _ = LoadOptionsAsync();
    }

    private async System.Threading.Tasks.Task LoadOptionsAsync()
    {
        var taskService = new DetectionTaskService(new DetectionEngine(), new SystemLogService());
        var tasks = await taskService.GetAllAsync(new Core.DTOs.Common.PagedRequest { PageIndex = 1, PageSize = 1000 });
        var products = await _productService.GetAllAsync(new ProductQueryRequest { PageIndex = 1, PageSize = 1000 });

        TaskOptions = new ObservableCollection<SelectOption>(tasks.Items.Select(t => new SelectOption { Value = t.Id.ToString(), Label = t.Name }));
        ProductOptions = new ObservableCollection<SelectOption>(products.Items.Select(p => new SelectOption { Value = p.Id.ToString(), Label = p.Name }));
    }

    partial void OnGroupByChanged(string value) { }

    partial void OnGroupByIndexChanged(int value)
    {
        GroupBy = value switch { 1 => "Task", 2 => "Product", _ => "Day" };
    }

    private async System.Threading.Tasks.Task SearchAsync()
    {
        IsLoading = true;
        try
        {
            var request = new StatisticsQueryRequest
            {
                TaskId = SelectedTaskOption != null && Guid.TryParse(SelectedTaskOption.Value, out var tid) ? tid : null,
                ProductId = SelectedProductOption != null && Guid.TryParse(SelectedProductOption.Value, out var pid) ? pid : null,
                OperatorName = string.IsNullOrEmpty(FilterOperatorName) ? null : FilterOperatorName,
                StartTime = StartTime,
                EndTime = EndTime,
                GroupBy = GroupBy
            };

            var result = await _statisticsService.QueryAsync(request);

            TotalCount = result.TotalCount;
            OkCount = result.OkCount;
            NgCount = result.NgCount;
            PassRate = $"{result.PassRate:F2}%";
            Groups = new ObservableCollection<StatisticsGroupItem>(result.Groups);
            NgReasons = new ObservableCollection<NgReasonItem>(result.NgReasons);
        }
        finally
        {
            IsLoading = false;
        }
    }

    private async System.Threading.Tasks.Task ExportAsync()
    {
        var request = new StatisticsQueryRequest
        {
            TaskId = SelectedTaskOption != null && Guid.TryParse(SelectedTaskOption.Value, out var tid) ? tid : null,
            ProductId = SelectedProductOption != null && Guid.TryParse(SelectedProductOption.Value, out var pid) ? pid : null,
            OperatorName = string.IsNullOrEmpty(FilterOperatorName) ? null : FilterOperatorName,
            StartTime = StartTime,
            EndTime = EndTime,
            GroupBy = GroupBy
        };

        var filePath = $"detection_statistics_{DateTime.Now:yyyyMMddHHmmss}.csv";
        await _statisticsService.ExportAsync(request, filePath);
    }

    private void ClearFilters()
    {
        SelectedTaskOption = null;
        SelectedProductOption = null;
        FilterOperatorName = string.Empty;
        StartTime = null;
        EndTime = null;
        GroupBy = "Day";
    }
}

public class SelectOption
{
    public string Value { get; set; } = "";
    public string Label { get; set; } = "";
}