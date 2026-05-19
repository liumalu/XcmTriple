using System.Threading.Channels;
using XcmTriple.Core.DTOs.Common;
using XcmTriple.Core.DTOs;

namespace XcmTriple.Core.Interfaces;

public interface IDetectionLogService
{
    Task<PagedResponse<DetectionLogDto>> QueryAsync(DetectionLogQueryRequest request);
    Channel<DetectionResultDto> LogQueue { get; }
}

public class DetectionLogQueryRequest : PagedRequest
{
    public Guid? TaskId { get; set; }
    public string? Barcode { get; set; }
    public string? Result { get; set; }
    public DateTime? StartTime { get; set; }
    public DateTime? EndTime { get; set; }
}

public class DetectionLogDto
{
    public Guid Id { get; set; }
    public Guid TaskId { get; set; }
    public string Barcode { get; set; } = string.Empty;
    public DateTime DetectionTime { get; set; }
    public string Result { get; set; } = string.Empty;
    public string? ImagePath { get; set; }
    public string? RejectReason { get; set; }
}