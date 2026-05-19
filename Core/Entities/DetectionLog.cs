using XcmTriple.Core.Enums;

namespace XcmTriple.Core.Entities;

public class DetectionLog : BaseEntity
{
    public Guid TaskId { get; set; }
    public DetectionTask Task { get; set; } = null!;
    public string Barcode { get; set; } = string.Empty;
    public DateTime DetectionTime { get; set; }
    public DetectionResult Result { get; set; }
    public string? ImagePath { get; set; }
    public string? RejectReason { get; set; }
}