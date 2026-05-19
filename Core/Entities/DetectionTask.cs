using XcmTriple.Core.Enums;

namespace XcmTriple.Core.Entities;

public class DetectionTask : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public Guid ProductId { get; set; }
    public Product Product { get; set; } = null!;
    public XcmTriple.Core.Enums.TaskStatus Status { get; set; } = XcmTriple.Core.Enums.TaskStatus.Created;
    public DateTime PlannedStartTime { get; set; }
    public DateTime? ActualStartTime { get; set; }
    public int TotalCount { get; set; }
    public int OkCount { get; set; }
    public int NgCount { get; set; }
    public ICollection<DetectionLog> DetectionLogs { get; set; } = new List<DetectionLog>();

    // Audit fields for task approval workflow
    public Guid? AuditorId { get; set; }
    public string AuditorName { get; set; } = string.Empty;
    public DateTime? AuditTime { get; set; }
}