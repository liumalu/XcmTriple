using XcmTriple.Core.DTOs;

namespace XcmTriple.Core.Interfaces;

public interface IDetectionEngine
{
    Task<bool> ConnectAsync(string ip, int port);
    Task DisconnectAsync();
    Task SendConfigAsync(VisionMasterConfigDto config);
    Task StartTaskAsync(Guid taskId);
    Task StopTaskAsync(Guid taskId);
    bool IsConnected { get; }
    string? RtspUrl { get; set; }
    event Action<DetectionResultDto>? OnResultReceived;
    event Action<bool>? OnConnectionStateChanged;
    event Action? OnHeartbeatReceived;
    event Action? OnHeartbeatLost;
    event Action? OnReconnecting;
    event Action? OnReconnected;
}

public class VisionMasterConfigDto
{
    public Guid ProductId { get; set; }
    public string ProductCode { get; set; } = string.Empty;
    public string AlgorithmScheme { get; set; } = string.Empty;
    public string RecipeParams { get; set; } = string.Empty;
    public int TimeoutMs { get; set; } = 5000;
    public string RecipePath { get; set; } = string.Empty;
    public string OkImagePath { get; set; } = string.Empty;
    public string NgImagePath { get; set; } = string.Empty;
}