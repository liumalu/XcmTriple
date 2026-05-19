using System;
using System.Timers;
using XcmTriple.Core.DTOs;
using XcmTriple.Core.Enums;
using XcmTriple.Core.Interfaces;

namespace XcmTriple.Services.DetectionEngine;

public class MockDetectionEngine : IDetectionEngine, IDisposable
{
    private readonly Random _random = new();
    private System.Timers.Timer? _resultTimer;
    private Guid _currentTaskId;

    public int ResultsPerSecond { get; set; } = 5;
    public double OkRatio { get; set; } = 0.95;

    public bool IsConnected { get; private set; }

    public string? RtspUrl { get; set; }

    public event Action<DetectionResultDto>? OnResultReceived;
    public event Action<bool>? OnConnectionStateChanged;
    public event Action? OnHeartbeatReceived;
    public event Action? OnHeartbeatLost;
    public event Action? OnReconnecting;
    public event Action? OnReconnected;

    public Task<bool> ConnectAsync(string ip, int port)
    {
        IsConnected = true;
        OnConnectionStateChanged?.Invoke(true);
        return Task.FromResult(true);
    }

    public Task DisconnectAsync()
    {
        StopResultGeneration();
        IsConnected = false;
        OnConnectionStateChanged?.Invoke(false);
        return Task.CompletedTask;
    }

    public Task SendConfigAsync(VisionMasterConfigDto config)
    {
        return Task.CompletedTask;
    }

    public Task StartTaskAsync(Guid taskId)
    {
        _currentTaskId = taskId;
        StartResultGeneration();
        return Task.CompletedTask;
    }

    public Task StopTaskAsync(Guid taskId)
    {
        StopResultGeneration();
        return Task.CompletedTask;
    }

    private void StartResultGeneration()
    {
        StopResultGeneration();

        if (ResultsPerSecond <= 0) return;

        var intervalMs = 1000.0 / ResultsPerSecond;
        _resultTimer = new System.Timers.Timer(intervalMs);
        _resultTimer.Elapsed += OnTimerElapsed;
        _resultTimer.AutoReset = true;
        _resultTimer.Start();
    }

    private void StopResultGeneration()
    {
        if (_resultTimer != null)
        {
            _resultTimer.Stop();
            _resultTimer.Elapsed -= OnTimerElapsed;
            _resultTimer.Dispose();
            _resultTimer = null;
        }
    }

    private void OnTimerElapsed(object? sender, ElapsedEventArgs e)
    {
        var isOk = _random.NextDouble() < OkRatio;
        var result = new DetectionResultDto
        {
            TaskId = _currentTaskId,
            Barcode = $"BAR{DateTime.Now:yyyyMMddHHmmss}",
            DetectionTime = DateTime.Now,
            Result = isOk ? DetectionResult.OK : DetectionResult.NG,
            ImagePath = isOk ? "/images/ok/test.jpg" : "/images/ng/test.jpg",
            ProductionDate = "2024-05-12",
            ExpiryDate = "2025-05-12",
            BatchNumber = "A20240512",
            RejectReason = isOk ? null : "日期格式错误"
        };

        OnResultReceived?.Invoke(result);
    }

    public void Dispose()
    {
        StopResultGeneration();
    }
}
