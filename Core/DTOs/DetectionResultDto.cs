using XcmTriple.Core.Enums;

namespace XcmTriple.Core.DTOs;

public class DetectionResultDto
{
    public Guid TaskId { get; set; }
    public string Barcode { get; set; } = string.Empty;
    public DateTime DetectionTime { get; set; }
    public DetectionResult Result { get; set; }
    public string? ImagePath { get; set; }
    public string? RejectReason { get; set; }
    public string? ProductionDate { get; set; }
    public string? ExpiryDate { get; set; }
    public string? BatchNumber { get; set; }
}