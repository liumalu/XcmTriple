using XcmTriple.Core.DTOs.Common;
using XcmTriple.Core.Enums;

namespace XcmTriple.Core.Interfaces;

public interface ISystemLogService
{
    Task LogAsync(Guid? userId, string action, string? details);
    Task LogAuditAsync(
        AuditActionType actionType,
        Guid? entityId,
        string? entityName,
        Guid? operatorId,
        string? operatorName,
        Guid? auditorId,
        string? auditorName,
        string? originalStatus,
        string? newStatus);
    Task<PagedResponse<SystemLogDto>> QueryAsync(SystemLogQueryRequest request);
    Task ExportAsync(DateTime start, DateTime end, string filePath);
}

public class SystemLogQueryRequest : PagedRequest
{
    public Guid? UserId { get; set; }
    public string? Action { get; set; }
    public DateTime? StartTime { get; set; }
    public DateTime? EndTime { get; set; }
    public Guid? EntityId { get; set; }
    public AuditActionType? AuditActionType { get; set; }
}

public class SystemLogDto
{
    public Guid Id { get; set; }
    public Guid? UserId { get; set; }
    public string? Username { get; set; }
    public string Action { get; set; } = string.Empty;
    public string? Details { get; set; }
    public DateTime Timestamp { get; set; }
}