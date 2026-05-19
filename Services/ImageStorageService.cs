using System.Threading.Channels;
using Microsoft.Extensions.Hosting;
using XcmTriple.Core.DTOs;
using XcmTriple.Core.Enums;
using XcmTriple.Core.Interfaces;

namespace XcmTriple.Services;

public class ImageStorageService : BackgroundService, IImageStorageService
{
    private readonly Channel<DetectionResultDto> _channel;
    private string _okImagePath = "/images/ok";
    private string _ngImagePath = "/images/ng";

    public Channel<DetectionResultDto> ImageQueue => _channel;
    public bool IsRunning => !_channel.Reader.Completion.IsCompleted;

    public ImageStorageService()
    {
        _channel = Channel.CreateUnbounded<DetectionResultDto>(new UnboundedChannelOptions
        {
            SingleReader = true,
            SingleWriter = false
        });
    }

    public void Configure(string okPath, string ngPath)
    {
        _okImagePath = okPath;
        _ngImagePath = ngPath;
    }

    public async Task SaveImageAsync(DetectionResultDto result)
    {
        await _channel.Writer.WriteAsync(result);
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        await foreach (var result in _channel.Reader.ReadAllAsync(stoppingToken))
        {
            try
            {
                await SaveToFileSystemAsync(result);
            }
            catch
            {
                // Log error but continue processing
            }
        }
    }

    private async Task SaveToFileSystemAsync(DetectionResultDto result)
    {
        var folder = result.Result == DetectionResult.OK ? _okImagePath : _ngImagePath;
        var filename = $"{result.TaskId}_{DateTime.Now:yyyyMMddHHmmss}_{Guid.NewGuid():N}.jpg";
        var fullPath = Path.Combine(folder, filename);

        // Ensure directory exists
        Directory.CreateDirectory(folder);

        // If result has image data from VisionMaster, save it
        // For now, just record the path
        result.ImagePath = fullPath;

        // Simulate async write (actual implementation would copy image from VisionMaster)
        await Task.CompletedTask;
    }
}