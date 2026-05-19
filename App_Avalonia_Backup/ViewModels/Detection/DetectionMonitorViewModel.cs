using System;
using System.Collections.ObjectModel;
using Avalonia.Media;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using XcmTriple.Core.DTOs;
using XcmTriple.Core.Enums;
using XcmTriple.Core.Interfaces;
using XcmTriple.Services;
using XcmTriple.Services.DetectionEngine;

namespace XcmTriple.App.ViewModels.Detection;

public partial class DetectionMonitorViewModel : ObservableObject
{
    private readonly IDetectionTaskService _taskService;
    private readonly IDetectionEngine _detectionEngine;
    private Guid _taskId;

    [ObservableProperty] private string _taskName = string.Empty;
    [ObservableProperty] private string _productName = string.Empty;
    [ObservableProperty] private string _taskStatus = "未启动";
    [ObservableProperty] private int _okCount;
    [ObservableProperty] private int _ngCount;
    [ObservableProperty] private string _qualifiedRate = "0%";
    [ObservableProperty] private bool _visionMasterConnected;

    [ObservableProperty] private string _currentResultText = "等待检测";

    [ObservableProperty] private IBrush _currentResultBackgroundColor = new SolidColorBrush(Color.FromRgb(0x2D, 0x2D, 0x30));

    [ObservableProperty] private ObservableCollection<DetectionLogItemViewModel> _detectionLogs = new();

    public DetectionMonitorViewModel(IDetectionTaskService taskService, IDetectionEngine detectionEngine)
    {
        _taskService = taskService;
        _detectionEngine = detectionEngine;
    }

    public DetectionMonitorViewModel() : this(new DetectionTaskService(new DetectionEngine(), new SystemLogService()), new DetectionEngine())
    {
    }

    public async System.Threading.Tasks.Task LoadTaskAsync(Guid taskId)
    {
        _taskId = taskId;
        var task = await _taskService.GetByIdAsync(taskId);
        if (task == null) return;

        TaskName = task.Name;
        ProductName = task.ProductName;
        TaskStatus = task.Status;

        // 连接 VisionMaster (默认 127.0.0.1:3001)
        var vmIp = "127.0.0.1";
        var vmPort = 3001;
        await _detectionEngine.ConnectAsync(vmIp, vmPort);

        _detectionEngine.OnResultReceived += OnDetectionResultReceived;
        _detectionEngine.OnConnectionStateChanged += OnVmConnectionChanged;
        VisionMasterConnected = _detectionEngine.IsConnected;
    }

    private void OnDetectionResultReceived(DetectionResultDto result)
    {
        if (result.TaskId != _taskId) return;

        Avalonia.Threading.Dispatcher.UIThread.Post(() =>
        {
            if (result.Result == DetectionResult.OK)
            {
                OkCount++;
                CurrentResultText = "OK";
                CurrentResultBackgroundColor = new SolidColorBrush(Color.FromRgb(0x28, 0xA7, 0x45));
            }
            else
            {
                NgCount++;
                CurrentResultText = "NG";
                CurrentResultBackgroundColor = new SolidColorBrush(Color.FromRgb(0xDC, 0x35, 0x45));
            }

            UpdateQualifiedRate();

            DetectionLogs.Insert(0, new DetectionLogItemViewModel
            {
                Time = result.DetectionTime.ToString("HH:mm:ss.fff"),
                Result = result.Result.ToString(),
                BatchNumber = result.BatchNumber ?? "",
                ImagePath = result.ImagePath ?? ""
            });

            while (DetectionLogs.Count > 100)
                DetectionLogs.RemoveAt(DetectionLogs.Count - 1);
        });
    }

    private void OnVmConnectionChanged(bool connected)
    {
        Avalonia.Threading.Dispatcher.UIThread.Post(() =>
        {
            VisionMasterConnected = connected;
        });
    }

    private void UpdateQualifiedRate()
    {
        var total = OkCount + NgCount;
        if (total > 0)
            QualifiedRate = $"{100.0 * OkCount / total:F2}%";
    }

    [RelayCommand]
    public async System.Threading.Tasks.Task StartAsync()
    {
        await _detectionEngine.StartTaskAsync(_taskId);
        TaskStatus = "运行中";
    }

    [RelayCommand]
    public async System.Threading.Tasks.Task StopAsync()
    {
        await _detectionEngine.StopTaskAsync(_taskId);
        TaskStatus = "已停止";
    }

    [RelayCommand]
    public void ResetCount()
    {
        OkCount = 0;
        NgCount = 0;
        QualifiedRate = "0%";
        DetectionLogs.Clear();
    }

    public void Cleanup()
    {
        _detectionEngine.OnResultReceived -= OnDetectionResultReceived;
        _detectionEngine.OnConnectionStateChanged -= OnVmConnectionChanged;
    }
}

public class DetectionLogItemViewModel
{
    public string Time { get; set; } = string.Empty;
    public string Result { get; set; } = string.Empty;
    public string BatchNumber { get; set; } = string.Empty;
    public string ImagePath { get; set; } = string.Empty;
}