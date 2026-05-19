using System.Net.Sockets;
using System.Text;
using System.Text.Json;
using System.Timers;
using XcmTriple.Core.DTOs;
using XcmTriple.Core.Interfaces;
using XcmTriple.Infrastructure.Configuration;

namespace XcmTriple.Services.DetectionEngine;

public class DetectionEngine : IDetectionEngine, IDisposable
{
    private TcpClient? _client;
    private NetworkStream? _stream;
    private CancellationTokenSource? _cts;
    private Task? _receiveTask;
    private bool _isConnected;
    private System.Timers.Timer? _heartbeatTimer;
    private int _missedHeartbeats = 0;
    private bool _isReconnecting = false;

    public bool IsConnected => _isConnected;
    public string? RtspUrl { get; set; }

    public event Action<DetectionResultDto>? OnResultReceived;
    public event Action<bool>? OnConnectionStateChanged;
    public event Action? OnHeartbeatReceived;
    public event Action? OnHeartbeatLost;
    public event Action? OnReconnecting;
    public event Action? OnReconnected;

    public async Task<bool> ConnectAsync(string ip, int port)
    {
        try
        {
            _client = new TcpClient();
            await _client.ConnectAsync(ip, port);
            _stream = _client.GetStream();
            _isConnected = true;
            OnConnectionStateChanged?.Invoke(true);

            _cts = new CancellationTokenSource();
            _receiveTask = ReceiveLoopAsync(_cts.Token);

            StartHeartbeat();

            return true;
        }
        catch
        {
            _isConnected = false;
            OnConnectionStateChanged?.Invoke(false);
            return false;
        }
    }

    public async Task DisconnectAsync()
    {
        _heartbeatTimer?.Dispose();
        _heartbeatTimer = null;
        _cts?.Cancel();
        _stream?.Close();
        _client?.Close();
        _isConnected = false;
        OnConnectionStateChanged?.Invoke(false);
    }

    public async Task SendConfigAsync(VisionMasterConfigDto config)
    {
        if (!_isConnected || _stream == null)
            throw new InvalidOperationException("Not connected to VisionMaster");

        var json = JsonSerializer.Serialize(new { type = "config", data = config });
        var bytes = Encoding.UTF8.GetBytes(json + "\n");
        await _stream.WriteAsync(bytes);
    }

    public async Task StartTaskAsync(Guid taskId)
    {
        if (!_isConnected || _stream == null)
            throw new InvalidOperationException("Not connected to VisionMaster");

        var json = JsonSerializer.Serialize(new { type = "start", taskId = taskId.ToString() });
        var bytes = Encoding.UTF8.GetBytes(json + "\n");
        await _stream.WriteAsync(bytes);
    }

    public async Task StopTaskAsync(Guid taskId)
    {
        if (!_isConnected || _stream == null)
            throw new InvalidOperationException("Not connected to VisionMaster");

        var json = JsonSerializer.Serialize(new { type = "stop", taskId = taskId.ToString() });
        var bytes = Encoding.UTF8.GetBytes(json + "\n");
        await _stream.WriteAsync(bytes);
    }

    private async Task ReceiveLoopAsync(CancellationToken ct)
    {
        var buffer = new byte[4096];
        var sb = new StringBuilder();

        while (!ct.IsCancellationRequested && _stream != null)
        {
            try
            {
                var bytesRead = await _stream.ReadAsync(buffer, ct);
                if (bytesRead == 0) break;

                var text = Encoding.UTF8.GetString(buffer, 0, bytesRead);
                sb.Append(text);

                while (sb.ToString().Contains('\n'))
                {
                    var content = sb.ToString();
                    var newlineIndex = content.IndexOf('\n');
                    var message = content.Substring(0, newlineIndex);
                    sb.Remove(0, newlineIndex + 1);

                    ProcessMessage(message);
                }
            }
            catch (OperationCanceledException)
            {
                break;
            }
            catch
            {
                break;
            }
        }

        _isConnected = false;
        OnConnectionStateChanged?.Invoke(false);
    }

    private void ProcessMessage(string message)
    {
        try
        {
            if (message.Contains("heartbeat_ack"))
            {
                _missedHeartbeats = 0;
                OnHeartbeatReceived?.Invoke();
                return;
            }

            var doc = JsonDocument.Parse(message);
            var type = doc.RootElement.GetProperty("type").GetString();

            if (type == "result")
            {
                var result = doc.RootElement.GetProperty("data").Deserialize<DetectionResultDto>();
                if (result != null)
                {
                    OnResultReceived?.Invoke(result);
                }
            }
        }
        catch
        {
            // Log parsing error
        }
    }

    private void StartHeartbeat()
    {
        _heartbeatTimer?.Dispose();
        _heartbeatTimer = new System.Timers.Timer(5000);
        _heartbeatTimer.Elapsed += OnHeartbeatElapsed;
        _heartbeatTimer.AutoReset = true;
        _heartbeatTimer.Start();
    }

    private async void OnHeartbeatElapsed(object? sender, System.Timers.ElapsedEventArgs e)
    {
        if (!IsConnected || _isReconnecting) return;

        try
        {
            var json = JsonSerializer.Serialize(new { type = "heartbeat" });
            var bytes = Encoding.UTF8.GetBytes(json + "\n");
            if (_stream != null)
            {
                await _stream.WriteAsync(bytes);
                _missedHeartbeats++;
            }

            if (_missedHeartbeats >= 6)
            {
                OnHeartbeatLost?.Invoke();
                await ReconnectAsync();
            }
        }
        catch
        {
            await ReconnectAsync();
        }
    }

    private async Task ReconnectAsync()
    {
        if (_isReconnecting) return;
        _isReconnecting = true;

        OnReconnecting?.Invoke();

        for (int i = 0; i < 3; i++)
        {
            try
            {
                await Task.Delay(3000);
                var ip = ConfigurationManager.Instance.GetConfig("VisionMaster:Ip") ?? "192.168.1.100";
                var portStr = ConfigurationManager.Instance.GetConfig("VisionMaster:Port") ?? "5000";
                int.TryParse(portStr, out var port);

                await DisconnectAsync();
                if (await ConnectAsync(ip, port))
                {
                    _isReconnecting = false;
                    _missedHeartbeats = 0;
                    OnReconnected?.Invoke();
                    return;
                }
            }
            catch { }
        }

        _isReconnecting = false;
    }

    public void Dispose()
    {
        _cts?.Cancel();
        _cts?.Dispose();
        _stream?.Dispose();
        _client?.Dispose();
    }
}