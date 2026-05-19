using System;
using CommunityToolkit.Mvvm.ComponentModel;

namespace XcmTriple.App.ViewModels.Common;

public abstract class ViewModelBase : ObservableObject
{
}

public class DetectionLogItemViewModel : ObservableObject
{
    public string Barcode { get; set; } = string.Empty;
    public DateTime DetectionTime { get; set; }
    public string Result { get; set; } = string.Empty;
    public string ImagePath { get; set; } = string.Empty;
}

public class SystemLogItemViewModel : ObservableObject
{
    public Guid Id { get; set; }
    public Guid UserId { get; set; }
    public string Username { get; set; } = string.Empty;
    public string Action { get; set; } = string.Empty;
    public string Details { get; set; } = string.Empty;
    public DateTime Timestamp { get; set; }
}

public class AuditLogItemViewModel : ObservableObject
{
    public Guid Id { get; set; }
    public DateTime Timestamp { get; set; }
    public string Action { get; set; } = string.Empty;
    public string TaskName { get; set; } = string.Empty;
    public string OperatorName { get; set; } = string.Empty;
    public string AuditorName { get; set; } = string.Empty;
    public string OriginalStatus { get; set; } = string.Empty;
    public string NewStatus { get; set; } = string.Empty;
    public string Details { get; set; } = string.Empty;
}
