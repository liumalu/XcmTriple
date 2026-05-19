using XcmTriple.Core.DTOs;
using XcmTriple.Core.Enums;

namespace XcmTriple.Services.DetectionEngine;

public class ResultHandler
{
    public event Action<DetectionResultDto>? OnResultReady;

    public void HandleResult(DetectionResultDto result)
    {
        // Validate result
        if (string.IsNullOrEmpty(result.Barcode))
        {
            result.RejectReason = "Invalid barcode";
            result.Result = DetectionResult.NG;
        }

        // Check required fields based on product config
        // This would typically consult product config to validate OCR results
        if (result.Result == DetectionResult.NG && string.IsNullOrEmpty(result.RejectReason))
        {
            result.RejectReason = "Detection failed";
        }

        // Publish event for async processing
        OnResultReady?.Invoke(result);
    }

    public async Task ProcessResultAsync(DetectionResultDto result, Func<DetectionResultDto, Task> saveImage, Func<DetectionResultDto, Task> saveLog)
    {
        // Trigger async image storage
        _ = Task.Run(() => saveImage(result));

        // Trigger async log persistence
        _ = Task.Run(() => saveLog(result));
    }
}