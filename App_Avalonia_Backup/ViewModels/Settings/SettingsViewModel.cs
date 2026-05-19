using System;
using System.Collections.ObjectModel;
using System.Net;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using XcmTriple.App.ViewModels.Common;
using XcmTriple.Core.Interfaces;
using XcmTriple.Infrastructure.Configuration;
using XcmTriple.Services.DetectionEngine;

namespace XcmTriple.App.ViewModels.Settings;

public partial class SettingsViewModel : ViewModelBase
{
    [ObservableProperty]
    private string _visionMasterIp = "192.168.1.100";

    [ObservableProperty]
    private int _visionMasterPort = 5000;

    [ObservableProperty]
    private string _okImagePath = "/images/ok";

    [ObservableProperty]
    private string _ngImagePath = "/images/ng";

    // PLC Configuration
    [ObservableProperty]
    private string _plcIp = "192.168.1.10";

    [ObservableProperty]
    private int _plcPort = 502;

    [ObservableProperty]
    private int _plcConnectionTimeout = 3000;

    [ObservableProperty]
    private int _plcRetryCount = 3;

    [ObservableProperty]
    private string _plcStatusMessage = string.Empty;

    [ObservableProperty]
    private bool _isPlcConnected;

    [ObservableProperty]
    private string _plcConnectionStatus = "未连接";

    // Camera Configuration
    [ObservableProperty]
    private string _cameraIp = "192.168.1.20";

    [ObservableProperty]
    private int _cameraPort = 8000;

    [ObservableProperty]
    private string _cameraResolution = "1920x1080";

    [ObservableProperty]
    private double _cameraExposure = 1000;

    [ObservableProperty]
    private double _cameraGain = 1.0;

    [ObservableProperty]
    private string _cameraTriggerMode = "External";

    [ObservableProperty]
    private string _cameraStatusMessage = string.Empty;

    [ObservableProperty]
    private bool _isCameraConnected;

    [ObservableProperty]
    private string _cameraConnectionStatus = "未连接";

    [ObservableProperty]
    private bool _isLoading;

    [ObservableProperty]
    private string _statusMessage = string.Empty;

    [ObservableProperty]
    private bool _isSaveSuccess;

    // Tab-specific status messages
    [ObservableProperty]
    private string _visionMasterStatusMessage = string.Empty;

    [ObservableProperty]
    private string _imageStorageStatusMessage = string.Empty;

    [ObservableProperty]
    private bool _isConnected;

    [ObservableProperty]
    private string _connectionStatus = "未连接";

    [ObservableProperty]
    private ObservableCollection<HeartbeatLogEntry> _heartbeatLogs = new();

    private DetectionEngine? _detectionEngine;

    public RelayCommand SaveVisionMasterCommand { get; }
    public RelayCommand SaveImageStorageCommand { get; }
    public RelayCommand SavePlcCommand { get; }
    public RelayCommand SaveCameraCommand { get; }
    public RelayCommand TestPlcConnectionCommand { get; }
    public RelayCommand TestCameraConnectionCommand { get; }

    public SettingsViewModel()
    {
        SaveVisionMasterCommand = new RelayCommand(async () => await SaveVisionMasterAsync(), () => !IsLoading);
        SaveImageStorageCommand = new RelayCommand(async () => await SaveImageStorageAsync(), () => !IsLoading);
        SavePlcCommand = new RelayCommand(async () => await SavePlcAsync(), () => !IsLoading);
        SaveCameraCommand = new RelayCommand(async () => await SaveCameraAsync(), () => !IsLoading);
        TestPlcConnectionCommand = new RelayCommand(async () => await TestPlcConnectionAsync(), () => !IsLoading);
        TestCameraConnectionCommand = new RelayCommand(async () => await TestCameraConnectionAsync(), () => !IsLoading);
        LoadSettings();
    }

    private void LoadSettings()
    {
        var config = ConfigurationManager.Instance;
        VisionMasterIp = config.GetConfig<string>("VisionMaster:Ip") ?? "192.168.1.100";
        if (int.TryParse(config.GetConfig<string>("VisionMaster:Port"), out var port))
            VisionMasterPort = port;
        OkImagePath = config.GetConfig<string>("ImageStorage:OkPath") ?? "/images/ok";
        NgImagePath = config.GetConfig<string>("ImageStorage:NgPath") ?? "/images/ng";

        // Load PLC configuration
        PlcIp = config.GetConfig<string>("Plc:Ip") ?? "192.168.1.10";
        if (int.TryParse(config.GetConfig<string>("Plc:Port"), out var plcPort))
            PlcPort = plcPort;
        if (int.TryParse(config.GetConfig<string>("Plc:Timeout"), out var plcTimeout))
            PlcConnectionTimeout = plcTimeout;
        if (int.TryParse(config.GetConfig<string>("Plc:RetryCount"), out var plcRetry))
            PlcRetryCount = plcRetry;

        // Load Camera configuration
        CameraIp = config.GetConfig<string>("Camera:Ip") ?? "192.168.1.20";
        if (int.TryParse(config.GetConfig<string>("Camera:Port"), out var camPort))
            CameraPort = camPort;
        CameraResolution = config.GetConfig<string>("Camera:Resolution") ?? "1920x1080";
        if (double.TryParse(config.GetConfig<string>("Camera:Exposure"), out var exposure))
            CameraExposure = exposure;
        if (double.TryParse(config.GetConfig<string>("Camera:Gain"), out var gain))
            CameraGain = gain;
        CameraTriggerMode = config.GetConfig<string>("Camera:TriggerMode") ?? "External";
    }

    private async System.Threading.Tasks.Task SaveVisionMasterAsync()
    {
        if (!IPAddress.TryParse(VisionMasterIp, out _))
        {
            VisionMasterStatusMessage = "无效的 IP 地址格式";
            return;
        }

        if (VisionMasterPort <= 0 || VisionMasterPort > 65535)
        {
            VisionMasterStatusMessage = "端口必须在 1-65535 之间";
            return;
        }

        try
        {
            var config = ConfigurationManager.Instance;
            config.SetConfig("VisionMaster:Ip", VisionMasterIp);
            config.SetConfig("VisionMaster:Port", VisionMasterPort.ToString());
            VisionMasterStatusMessage = "保存成功";
        }
        catch (Exception ex)
        {
            VisionMasterStatusMessage = $"保存失败: {ex.Message}";
        }
        await System.Threading.Tasks.Task.CompletedTask;
    }

    private async System.Threading.Tasks.Task SaveImageStorageAsync()
    {
        if (string.IsNullOrWhiteSpace(OkImagePath))
        {
            ImageStorageStatusMessage = "OK 图片路径不能为空";
            return;
        }

        if (string.IsNullOrWhiteSpace(NgImagePath))
        {
            ImageStorageStatusMessage = "NG 图片路径不能为空";
            return;
        }

        try
        {
            var config = ConfigurationManager.Instance;
            config.SetConfig("ImageStorage:OkPath", OkImagePath);
            config.SetConfig("ImageStorage:NgPath", NgImagePath);
            ImageStorageStatusMessage = "保存成功";
        }
        catch (Exception ex)
        {
            ImageStorageStatusMessage = $"保存失败: {ex.Message}";
        }
        await System.Threading.Tasks.Task.CompletedTask;
    }

    private async System.Threading.Tasks.Task SavePlcAsync()
    {
        if (!IPAddress.TryParse(PlcIp, out _))
        {
            PlcStatusMessage = "无效的 IP 地址格式";
            return;
        }

        if (PlcPort <= 0 || PlcPort > 65535)
        {
            PlcStatusMessage = "端口必须在 1-65535 之间";
            return;
        }

        try
        {
            var config = ConfigurationManager.Instance;
            config.SetConfig("Plc:Ip", PlcIp);
            config.SetConfig("Plc:Port", PlcPort.ToString());
            config.SetConfig("Plc:Timeout", PlcConnectionTimeout.ToString());
            config.SetConfig("Plc:RetryCount", PlcRetryCount.ToString());
            PlcStatusMessage = "保存成功";
        }
        catch (Exception ex)
        {
            PlcStatusMessage = $"保存失败: {ex.Message}";
        }
        await System.Threading.Tasks.Task.CompletedTask;
    }

    private async System.Threading.Tasks.Task SaveCameraAsync()
    {
        if (!IPAddress.TryParse(CameraIp, out _))
        {
            CameraStatusMessage = "无效的 IP 地址格式";
            return;
        }

        if (CameraPort <= 0 || CameraPort > 65535)
        {
            CameraStatusMessage = "端口必须在 1-65535 之间";
            return;
        }

        try
        {
            var config = ConfigurationManager.Instance;
            config.SetConfig("Camera:Ip", CameraIp);
            config.SetConfig("Camera:Port", CameraPort.ToString());
            config.SetConfig("Camera:Resolution", CameraResolution);
            config.SetConfig("Camera:Exposure", CameraExposure.ToString());
            config.SetConfig("Camera:Gain", CameraGain.ToString());
            config.SetConfig("Camera:TriggerMode", CameraTriggerMode);
            CameraStatusMessage = "保存成功";
        }
        catch (Exception ex)
        {
            CameraStatusMessage = $"保存失败: {ex.Message}";
        }
        await System.Threading.Tasks.Task.CompletedTask;
    }

    private async System.Threading.Tasks.Task TestPlcConnectionAsync()
    {
        // Placeholder - actual Modbus TCP connection test would go here
        await System.Threading.Tasks.Task.Delay(500);
        IsPlcConnected = false;
        PlcConnectionStatus = "连接测试暂未实现";
    }

    private async System.Threading.Tasks.Task TestCameraConnectionAsync()
    {
        // Placeholder - actual camera connection test would go here
        await System.Threading.Tasks.Task.Delay(500);
        IsCameraConnected = false;
        CameraConnectionStatus = "连接测试暂未实现";
    }

    [RelayCommand]
    public async System.Threading.Tasks.Task TestConnectionAsync()
    {
        try
        {
            var ip = ConfigurationManager.Instance.GetConfig("VisionMaster:Ip") ?? "192.168.1.100";
            var portStr = ConfigurationManager.Instance.GetConfig("VisionMaster:Port") ?? "5000";
            int.TryParse(portStr, out var port);

            _detectionEngine = new DetectionEngine();
            _detectionEngine.OnHeartbeatReceived += OnHeartbeatReceived;
            _detectionEngine.OnHeartbeatLost += OnHeartbeatLost;
            _detectionEngine.OnReconnecting += OnReconnecting;
            _detectionEngine.OnReconnected += OnReconnected;
            _detectionEngine.OnConnectionStateChanged += OnConnectionStateChanged;

            var success = await _detectionEngine.ConnectAsync(ip, port);
            IsConnected = success;
            ConnectionStatus = success ? "已连接" : "连接失败";
        }
        catch (Exception ex)
        {
            ConnectionStatus = $"连接失败: {ex.Message}";
            IsConnected = false;
        }
    }

    private void OnHeartbeatReceived() => AddHeartbeatLog("✓ 收到心跳");
    private void OnHeartbeatLost() => AddHeartbeatLog("✗ 丢失心跳");
    private void OnReconnecting() => AddHeartbeatLog("⟳ 重连中...");
    private void OnReconnected() => AddHeartbeatLog("✓ 重连成功");

    private void OnConnectionStateChanged(bool connected)
    {
        Avalonia.Threading.Dispatcher.UIThread.Post(() =>
        {
            IsConnected = connected;
            ConnectionStatus = connected ? "已连接" : "已断开";
        });
    }

    private void AddHeartbeatLog(string message)
    {
        Avalonia.Threading.Dispatcher.UIThread.Post(() =>
        {
            HeartbeatLogs.Insert(0, new HeartbeatLogEntry
            {
                Time = DateTime.Now.ToString("HH:mm:ss"),
                Message = message
            });
            while (HeartbeatLogs.Count > 100) HeartbeatLogs.RemoveAt(HeartbeatLogs.Count - 1);
        });
    }

    public class HeartbeatLogEntry
    {
        public string Time { get; set; } = string.Empty;
        public string Message { get; set; } = string.Empty;
    }
}
