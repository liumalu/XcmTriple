using XcmTriple.Core.DTOs.Common;
using XcmTriple.Core.DTOs;

namespace XcmTriple.Core.Interfaces;

public interface IDetectionTaskService
{
    Task<PagedResponse<DetectionTaskDto>> GetAllAsync(PagedRequest request);
    Task<DetectionTaskDto?> GetByIdAsync(Guid id);
    Task<DetectionTaskDto> CreateAsync(CreateDetectionTaskRequest request);
    Task<DetectionTaskDto> UpdateAsync(Guid taskId, UpdateDetectionTaskRequest request);
    Task<DetectionTaskDto> SubmitForAuditAsync(Guid taskId, Guid operatorId, string operatorName);
    Task<DetectionTaskDto> ApproveAsync(Guid taskId, Guid auditorId, string auditorName);
    Task<DetectionTaskDto> RejectAsync(Guid taskId, Guid auditorId, string auditorName);
    Task DeleteAsync(Guid taskId);
    Task<DetectionTaskDto> StartAsync(Guid id);
    Task<DetectionTaskDto> PauseAsync(Guid id);
    Task<DetectionTaskDto> CompleteAsync(Guid id);
    Task<TaskStatisticsDto> GetStatisticsAsync(Guid id);
}

public class DetectionTaskDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public Guid ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public DateTime PlannedStartTime { get; set; }
    public DateTime? ActualStartTime { get; set; }
    public int TotalCount { get; set; }
    public int OkCount { get; set; }
    public int NgCount { get; set; }
    public double PassRate => TotalCount > 0 ? (double)OkCount / TotalCount * 100 : 0;
    public DateTime CreatedAt { get; set; }
}

public class CreateDetectionTaskRequest
{
    public string Name { get; set; } = string.Empty;
    public Guid ProductId { get; set; }
    public DateTime PlannedStartTime { get; set; }
}

public class UpdateDetectionTaskRequest
{
    public string Name { get; set; } = string.Empty;
    public Guid ProductId { get; set; }
    public DateTime PlannedStartTime { get; set; }
}

public class TaskStatisticsDto
{
    public Guid TaskId { get; set; }
    public int TotalCount { get; set; }
    public int OkCount { get; set; }
    public int NgCount { get; set; }
    public double PassRate { get; set; }
    public double CurrentSpeed { get; set; } // items per minute
    public DateTime LastUpdated { get; set; }
}