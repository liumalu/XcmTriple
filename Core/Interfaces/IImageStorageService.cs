using System.Threading.Channels;
using XcmTriple.Core.DTOs;

namespace XcmTriple.Core.Interfaces;

public interface IImageStorageService
{
    Task SaveImageAsync(DetectionResultDto result);
    Channel<DetectionResultDto> ImageQueue { get; }
    bool IsRunning { get; }
}