using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text.Json;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using XcmTriple.App.ViewModels.Common;
using XcmTriple.Core.DTOs;
using XcmTriple.Core.Enums;
using XcmTriple.Core.Interfaces;
using XcmTriple.Services;

namespace XcmTriple.App.ViewModels.Log;

public partial class LogQueryViewModel : ViewModelBase
{
    private readonly IDetectionLogService _logService;
    private readonly ISystemLogService _systemLogService;

    [ObservableProperty]
    private ObservableCollection<DetectionLogItemViewModel> _logs = new();

    [ObservableProperty]
    private ObservableCollection<SystemLogItemViewModel> _systemLogs = new();

    [ObservableProperty]
    private DetectionLogItemViewModel? _selectedLog;

    [ObservableProperty]
    private string _filterBarcode = string.Empty;

    [ObservableProperty]
    private string _filterResult = string.Empty;

    [ObservableProperty]
    private string _filterAction = string.Empty;

    [ObservableProperty]
    private string _filterUsername = string.Empty;

    [ObservableProperty]
    private DateTime? _startTime;

    [ObservableProperty]
    private DateTime? _endTime;

    [ObservableProperty]
    private int _currentPage = 1;

    [ObservableProperty]
    private int _totalPages = 1;

    [ObservableProperty]
    private bool _isLoading;

    [ObservableProperty]
    private bool _showDetectionLogs = true;

    [ObservableProperty]
    private bool _showAuditLogs;

    [ObservableProperty]
    private ObservableCollection<AuditLogItemViewModel> _auditLogs = new();

    [ObservableProperty]
    private string _auditTaskName = string.Empty;

    [ObservableProperty]
    private string _auditOperatorName = string.Empty;

    [ObservableProperty]
    private string _auditAuditorName = string.Empty;

    [ObservableProperty]
    private AuditActionType? _auditActionTypeFilter;

    [ObservableProperty]
    private int _auditActionTypeFilterIndex; // 0=all, 1=SubmitForAudit, 2=Approve, 3=Reject

    public RelayCommand SearchCommand { get; }
    public RelayCommand ExportCommand { get; }
    public RelayCommand NextPageCommand { get; }
    public RelayCommand PrevPageCommand { get; }
    public RelayCommand<bool> ToggleLogTypeCommand { get; }
    public RelayCommand SearchAuditCommand { get; }
    public RelayCommand ExportAuditCommand { get; }
    public RelayCommand ShowAuditLogsCommand { get; }

    public LogQueryViewModel()
    {
        _logService = new DetectionLogService();
        _systemLogService = new SystemLogService();

        SearchCommand = new RelayCommand(async () => await SearchAsync());
        ExportCommand = new RelayCommand(async () => await ExportAsync());
        NextPageCommand = new RelayCommand(async () => await NextPageAsync(), () => CurrentPage < TotalPages);
        PrevPageCommand = new RelayCommand(async () => await PrevPageAsync(), () => CurrentPage > 1);
        ToggleLogTypeCommand = new RelayCommand<bool>(b => { ShowDetectionLogs = b; ShowAuditLogs = false; });

        SearchAuditCommand = new RelayCommand(async () => await SearchAuditAsync());
        ExportAuditCommand = new RelayCommand(async () => await ExportAuditAsync());
        ShowAuditLogsCommand = new RelayCommand(() => { ShowAuditLogs = true; ShowDetectionLogs = false; });

        _ = SearchAsync();
    }

    private async System.Threading.Tasks.Task SearchAsync()
    {
        IsLoading = true;
        try
        {
            if (ShowDetectionLogs)
            {
                var response = await _logService.QueryAsync(new DetectionLogQueryRequest
                {
                    Barcode = string.IsNullOrEmpty(FilterBarcode) ? null : FilterBarcode,
                    Result = string.IsNullOrEmpty(FilterResult) ? null : FilterResult,
                    StartTime = StartTime,
                    EndTime = EndTime,
                    PageIndex = CurrentPage,
                    PageSize = 20
                });

                Logs = new ObservableCollection<DetectionLogItemViewModel>(
                    response.Items.Select(l => new DetectionLogItemViewModel
                    {
                        Barcode = l.Barcode,
                        DetectionTime = l.DetectionTime,
                        Result = l.Result,
                        ImagePath = l.ImagePath ?? string.Empty
                    })
                );

                TotalPages = response.TotalPages;
            }
            else
            {
                var response = await _systemLogService.QueryAsync(new SystemLogQueryRequest
                {
                    Action = string.IsNullOrEmpty(FilterAction) ? null : FilterAction,
                    StartTime = StartTime,
                    EndTime = EndTime,
                    PageIndex = CurrentPage,
                    PageSize = 20
                });

                var items = response.Items;
                if (!string.IsNullOrEmpty(FilterUsername))
                    items = items.Where(l => l.Username != null && l.Username.Contains(FilterUsername, StringComparison.OrdinalIgnoreCase)).ToList();

                SystemLogs = new ObservableCollection<SystemLogItemViewModel>(
                    items.Select(l => new SystemLogItemViewModel
                    {
                        Id = l.Id,
                        UserId = l.UserId ?? Guid.Empty,
                        Username = l.Username ?? "",
                        Action = l.Action,
                        Details = l.Details ?? string.Empty,
                        Timestamp = l.Timestamp
                    })
                );

                TotalPages = response.TotalPages;
            }
        }
        finally
        {
            IsLoading = false;
        }
    }

    private async System.Threading.Tasks.Task ExportAsync()
    {
        var logs = await _systemLogService.QueryAsync(new SystemLogQueryRequest
        {
            Action = string.IsNullOrEmpty(FilterAction) ? null : FilterAction,
            StartTime = StartTime,
            EndTime = EndTime,
            PageIndex = 1,
            PageSize = 10000
        });

        var filePath = $"system_logs_{DateTime.Now:yyyyMMddHHmmss}.csv";
        var sb = new System.Text.StringBuilder();
        sb.AppendLine("Id,Username,Action,Details,Timestamp");
        foreach (var log in logs.Items)
        {
            sb.AppendLine($"{log.Id},{EscapeCsv(log.Username ?? "")},{EscapeCsv(log.Action)},{EscapeCsv(log.Details ?? "")},{log.Timestamp:yyyy-MM-dd HH:mm:ss}");
        }
        await System.IO.File.WriteAllTextAsync(filePath, sb.ToString());
    }

    private static string EscapeCsv(string value) =>
        value.Contains(',') ? $"\"{value}\"" : value;

    private async System.Threading.Tasks.Task NextPageAsync()
    {
        CurrentPage++;
        await SearchAsync();
    }

    private async System.Threading.Tasks.Task PrevPageAsync()
    {
        if (CurrentPage > 1)
        {
            CurrentPage--;
            await SearchAsync();
        }
    }

    private async System.Threading.Tasks.Task SearchAuditAsync()
    {
        IsLoading = true;
        try
        {
            AuditActionType? filterType = AuditActionTypeFilterIndex switch
            {
                1 => AuditActionType.SubmitForAudit,
                2 => AuditActionType.Approve,
                3 => AuditActionType.Reject,
                _ => null
            };

            var request = new SystemLogQueryRequest
            {
                AuditActionType = filterType,
                StartTime = StartTime,
                EndTime = EndTime,
                PageIndex = 1,
                PageSize = 100
            };
            var response = await _systemLogService.QueryAsync(request);

            var auditItems = response.Items
                .Where(l => IsAuditAction(l.Action))
                .Select(l => ParseAuditLog(l))
                .Where(a => a != null)
                .ToList();

            if (!string.IsNullOrEmpty(AuditTaskName))
                auditItems = auditItems.Where(a => a.TaskName.Contains(AuditTaskName, StringComparison.OrdinalIgnoreCase)).ToList();
            if (!string.IsNullOrEmpty(AuditOperatorName))
                auditItems = auditItems.Where(a => a.OperatorName.Contains(AuditOperatorName, StringComparison.OrdinalIgnoreCase)).ToList();
            if (!string.IsNullOrEmpty(AuditAuditorName))
                auditItems = auditItems.Where(a => a.AuditorName.Contains(AuditAuditorName, StringComparison.OrdinalIgnoreCase)).ToList();

            AuditLogs = new ObservableCollection<AuditLogItemViewModel>(auditItems!);
        }
        finally
        {
            IsLoading = false;
        }
    }

    private async System.Threading.Tasks.Task ExportAuditAsync()
    {
        await SearchAuditAsync();
        var filePath = $"audit_logs_{DateTime.Now:yyyyMMddHHmmss}.csv";
        var lines = new System.Text.StringBuilder();
        lines.AppendLine("Timestamp,Action,TaskName,OperatorName,AuditorName,OriginalStatus,NewStatus");
        foreach (var log in AuditLogs)
        {
            lines.AppendLine($"{log.Timestamp:yyyy-MM-dd HH:mm:ss},{log.Action},{log.TaskName},{log.OperatorName},{log.AuditorName},{log.OriginalStatus},{log.NewStatus}");
        }
        await System.IO.File.WriteAllTextAsync(filePath, lines.ToString());
    }

    private static bool IsAuditAction(string action) =>
        action is "SubmitForAudit" or "Approve" or "Reject";

    private AuditLogItemViewModel? ParseAuditLog(SystemLogDto log)
    {
        try
        {
            var json = System.Text.Json.JsonDocument.Parse(log.Details ?? "{}");
            var root = json.RootElement;

            return new AuditLogItemViewModel
            {
                Id = log.Id,
                Timestamp = log.Timestamp,
                Action = log.Action,
                TaskName = root.TryGetProperty("entityName", out var en) ? en.GetString() ?? "" : "",
                OperatorName = root.TryGetProperty("operatorName", out var on) ? on.GetString() ?? "" : "",
                AuditorName = root.TryGetProperty("auditorName", out var an) ? an.GetString() ?? "" : "",
                OriginalStatus = root.TryGetProperty("originalStatus", out var os) ? os.GetString() ?? "" : "",
                NewStatus = root.TryGetProperty("newStatus", out var ns) ? ns.GetString() ?? "" : "",
                Details = log.Details ?? ""
            };
        }
        catch
        {
            return null;
        }
    }
}
