using System;
using System.Collections.ObjectModel;
using System.Linq;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using XcmTriple.App.ViewModels.Common;
using XcmTriple.Core.DTOs.Common;
using XcmTriple.Core.Interfaces;

namespace XcmTriple.App.ViewModels.Task;

public partial class TaskViewModel : ViewModelBase
{
    private readonly IDetectionTaskService _taskService;

    public TaskViewModel(IDetectionTaskService taskService)
    {
        _taskService = taskService;

        RefreshCommand = new RelayCommand(async () => await LoadTasksAsync());
        CreateCommand = new RelayCommand(() => ShowCreateDialog());
        SubmitCommand = new RelayCommand(async () => await SubmitForAuditAsync(), () => SelectedTask?.Status == Core.Enums.TaskStatus.Created.ToString());
        ApproveCommand = new RelayCommand(async () => await ApproveAsync(), () => SelectedTask?.Status == Core.Enums.TaskStatus.Auditing.ToString());
        StartCommand = new RelayCommand(async () => await StartAsync(), () => SelectedTask?.Status == Core.Enums.TaskStatus.Running.ToString());
        PauseCommand = new RelayCommand(async () => await PauseAsync(), () => SelectedTask?.Status == Core.Enums.TaskStatus.Running.ToString());
        CompleteCommand = new RelayCommand(async () => await CompleteAsync(), () => SelectedTask?.Status == Core.Enums.TaskStatus.Completed.ToString());

        _ = LoadTasksAsync();
    }

    [ObservableProperty]
    private ObservableCollection<TaskItemViewModel> _tasks = new();

    [ObservableProperty]
    private TaskItemViewModel? _selectedTask;

    [ObservableProperty]
    private bool _isLoading;

    public RelayCommand RefreshCommand { get; }
    public RelayCommand CreateCommand { get; }
    public RelayCommand SubmitCommand { get; }
    public RelayCommand ApproveCommand { get; }
    public RelayCommand StartCommand { get; }
    public RelayCommand PauseCommand { get; }
    public RelayCommand CompleteCommand { get; }

    private async System.Threading.Tasks.Task LoadTasksAsync()
    {
        IsLoading = true;
        try
        {
            var response = await _taskService.GetAllAsync(new PagedRequest { PageIndex = 1, PageSize = 100 });
            Tasks = new ObservableCollection<TaskItemViewModel>(
                response.Items.Select(t => new TaskItemViewModel
                {
                    Id = t.Id,
                    Name = t.Name,
                    ProductId = t.ProductId,
                    Status = t.Status.ToString(),
                    TotalCount = t.TotalCount,
                    OkCount = t.OkCount,
                    NgCount = t.NgCount,
                    PassRate = t.TotalCount > 0 ? (double)t.OkCount / t.TotalCount * 100 : 0
                })
            );
        }
        finally
        {
            IsLoading = false;
        }
    }

    private void ShowCreateDialog() { }

    private async System.Threading.Tasks.Task SubmitForAuditAsync()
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

    private async System.Threading.Tasks.Task StartAsync()
    {
        if (SelectedTask == null) return;
        await _taskService.StartAsync(SelectedTask.Id);
        await LoadTasksAsync();
    }

    private async System.Threading.Tasks.Task PauseAsync()
    {
        if (SelectedTask == null) return;
        await _taskService.PauseAsync(SelectedTask.Id);
        await LoadTasksAsync();
    }

    private async System.Threading.Tasks.Task CompleteAsync()
    {
        if (SelectedTask == null) return;
        await _taskService.CompleteAsync(SelectedTask.Id);
        await LoadTasksAsync();
    }
}

public class TaskItemViewModel : ViewModelBase
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public Guid ProductId { get; set; }
    public string Status { get; set; } = string.Empty;
    public int TotalCount { get; set; }
    public int OkCount { get; set; }
    public int NgCount { get; set; }
    public double PassRate { get; set; }
}
