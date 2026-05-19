using Microsoft.EntityFrameworkCore;
using XcmTriple.Core.DTOs.Common;
using XcmTriple.Core.Entities;
using XcmTriple.Core.Enums;
using XcmTriple.Core.Interfaces;
using XcmTriple.Infrastructure.Data;

namespace XcmTriple.Services;

public class DetectionTaskService : IDetectionTaskService
{
    private readonly IDetectionEngine _detectionEngine;
    private readonly ISystemLogService _systemLogService;

    public DetectionTaskService(IDetectionEngine detectionEngine, ISystemLogService systemLogService)
    {
        _detectionEngine = detectionEngine;
        _systemLogService = systemLogService;
    }

    public async Task<PagedResponse<DetectionTaskDto>> GetAllAsync(PagedRequest request)
    {
        await using var db = new XcmTripleDbContext();
        var query = db.DetectionTasks.Include(t => t.Product).AsQueryable();

        var totalCount = await query.CountAsync();
        var items = await query
            .Skip((request.PageIndex - 1) * request.PageSize)
            .Take(request.PageSize)
            .Select(t => new DetectionTaskDto
            {
                Id = t.Id,
                Name = t.Name,
                ProductId = t.ProductId,
                ProductName = t.Product.Name,
                Status = t.Status.ToString(),
                PlannedStartTime = t.PlannedStartTime,
                ActualStartTime = t.ActualStartTime,
                TotalCount = t.TotalCount,
                OkCount = t.OkCount,
                NgCount = t.NgCount,
                CreatedAt = t.CreatedAt
            })
            .ToListAsync();

        return new PagedResponse<DetectionTaskDto>
        {
            Items = items,
            TotalCount = totalCount,
            PageIndex = request.PageIndex,
            PageSize = request.PageSize
        };
    }

    public async Task<DetectionTaskDto?> GetByIdAsync(Guid id)
    {
        await using var db = new XcmTripleDbContext();
        var task = await db.DetectionTasks.Include(t => t.Product).FirstOrDefaultAsync(t => t.Id == id);
        return task == null ? null : MapToDto(task);
    }

    public async Task<DetectionTaskDto> CreateAsync(CreateDetectionTaskRequest request)
    {
        await using var db = new XcmTripleDbContext();
        var task = new DetectionTask
        {
            Name = request.Name,
            ProductId = request.ProductId,
            PlannedStartTime = request.PlannedStartTime,
            Status = Core.Enums.TaskStatus.Created
        };
        db.DetectionTasks.Add(task);
        await db.SaveChangesAsync();
        return MapToDto(task);
    }

    public async Task<DetectionTaskDto> UpdateAsync(Guid taskId, UpdateDetectionTaskRequest request)
    {
        await using var db = new XcmTripleDbContext();
        var task = await db.DetectionTasks.FindAsync(taskId)
            ?? throw new InvalidOperationException($"Task {taskId} not found");

        if (task.Status == Core.Enums.TaskStatus.Running)
            throw new InvalidOperationException("Cannot update a running task");

        task.Name = request.Name;
        task.ProductId = request.ProductId;
        task.PlannedStartTime = request.PlannedStartTime;
        task.UpdatedAt = DateTime.UtcNow;

        await db.SaveChangesAsync();
        return MapToDto(task);
    }

    public async Task<DetectionTaskDto> StartAsync(Guid id)
    {
        await using var db = new XcmTripleDbContext();
        var task = await db.DetectionTasks.FindAsync(id)
            ?? throw new InvalidOperationException($"Task {id} not found");
        task.Status = Core.Enums.TaskStatus.Running;
        task.ActualStartTime = DateTime.UtcNow;
        await db.SaveChangesAsync();
        return MapToDto(task);
    }

    public async Task<DetectionTaskDto> PauseAsync(Guid id)
    {
        return await UpdateStatusAsync(id, Core.Enums.TaskStatus.Paused);
    }

    public async Task<DetectionTaskDto> CompleteAsync(Guid id)
    {
        return await UpdateStatusAsync(id, Core.Enums.TaskStatus.Completed);
    }

    public async Task<TaskStatisticsDto> GetStatisticsAsync(Guid id)
    {
        await using var db = new XcmTripleDbContext();
        var task = await db.DetectionTasks.FindAsync(id)
            ?? throw new InvalidOperationException($"Task {id} not found");

        return new TaskStatisticsDto
        {
            TaskId = task.Id,
            TotalCount = task.TotalCount,
            OkCount = task.OkCount,
            NgCount = task.NgCount,
            PassRate = task.TotalCount > 0 ? (double)task.OkCount / task.TotalCount * 100 : 0,
            CurrentSpeed = 0, // Would be calculated based on actual detection events
            LastUpdated = DateTime.UtcNow
        };
    }

    private async Task<DetectionTaskDto> UpdateStatusAsync(Guid id, Core.Enums.TaskStatus status)
    {
        await using var db = new XcmTripleDbContext();
        var task = await db.DetectionTasks.Include(t => t.Product).FirstOrDefaultAsync(t => t.Id == id)
            ?? throw new InvalidOperationException($"Task {id} not found");
        task.Status = status;
        if (status == Core.Enums.TaskStatus.Running && task.ActualStartTime == null)
        {
            task.ActualStartTime = DateTime.UtcNow;
        }
        await db.SaveChangesAsync();
        return MapToDto(task);
    }

    private static DetectionTaskDto MapToDto(DetectionTask task) => new()
    {
        Id = task.Id,
        Name = task.Name,
        ProductId = task.ProductId,
        ProductName = task.Product?.Name ?? string.Empty,
        Status = task.Status.ToString(),
        PlannedStartTime = task.PlannedStartTime,
        ActualStartTime = task.ActualStartTime,
        TotalCount = task.TotalCount,
        OkCount = task.OkCount,
        NgCount = task.NgCount,
        CreatedAt = task.CreatedAt
    };

    public async Task<DetectionTaskDto> SubmitForAuditAsync(Guid taskId, Guid operatorId, string operatorName)
    {
        await using var db = new XcmTripleDbContext();
        var task = await db.DetectionTasks.FindAsync(taskId)
            ?? throw new InvalidOperationException($"Task {taskId} not found");

        if (task.Status != Core.Enums.TaskStatus.Created)
            throw new InvalidOperationException("Only tasks in Created status can be submitted for audit");

        task.Status = Core.Enums.TaskStatus.Auditing;
        task.UpdatedAt = DateTime.UtcNow;
        task.UpdatedBy = operatorId;
        task.UpdatedByName = operatorName;

        await db.SaveChangesAsync();

        await _systemLogService.LogAuditAsync(
            AuditActionType.SubmitForAudit,
            task.Id, task.Name,
            operatorId, operatorName,
            null, null,
            Core.Enums.TaskStatus.Created.ToString(),
            Core.Enums.TaskStatus.Auditing.ToString());

        return MapToDto(task);
    }

    public async Task<DetectionTaskDto> ApproveAsync(Guid taskId, Guid auditorId, string auditorName)
    {
        await using var db = new XcmTripleDbContext();
        var task = await db.DetectionTasks.Include(t => t.Product).FirstOrDefaultAsync(t => t.Id == taskId)
            ?? throw new InvalidOperationException($"Task {taskId} not found");

        if (task.Status != Core.Enums.TaskStatus.Auditing)
            throw new InvalidOperationException("Only tasks in Auditing status can be approved");

        task.AuditorId = auditorId;
        task.AuditorName = auditorName;
        task.AuditTime = DateTime.UtcNow;
        task.Status = Core.Enums.TaskStatus.Running;
        task.UpdatedAt = DateTime.UtcNow;

        await db.SaveChangesAsync();

        await _systemLogService.LogAuditAsync(
            AuditActionType.Approve,
            task.Id, task.Name,
            task.UpdatedBy, task.UpdatedByName,
            auditorId, auditorName,
            Core.Enums.TaskStatus.Auditing.ToString(),
            Core.Enums.TaskStatus.Running.ToString());

        var config = new VisionMasterConfigDto
        {
            ProductId = task.ProductId,
            ProductCode = task.Product.Code,
            RecipePath = task.Product.RecipePath,
            RecipeParams = "{}",
            OkImagePath = "/images/ok",
            NgImagePath = "/images/ng"
        };

        try
        {
            await _detectionEngine.SendConfigAsync(config);
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Config push failed: {ex.Message}");
        }

        return MapToDto(task);
    }

    public async Task<DetectionTaskDto> RejectAsync(Guid taskId, Guid auditorId, string auditorName)
    {
        await using var db = new XcmTripleDbContext();
        var task = await db.DetectionTasks.FindAsync(taskId)
            ?? throw new InvalidOperationException($"Task {taskId} not found");

        if (task.Status != Core.Enums.TaskStatus.Auditing)
            throw new InvalidOperationException("Only tasks in Auditing status can be rejected");

        task.AuditorId = auditorId;
        task.AuditorName = auditorName;
        task.AuditTime = DateTime.UtcNow;
        task.Status = Core.Enums.TaskStatus.Created;
        task.UpdatedAt = DateTime.UtcNow;

        await db.SaveChangesAsync();

        await _systemLogService.LogAuditAsync(
            AuditActionType.Reject,
            task.Id, task.Name,
            task.UpdatedBy, task.UpdatedByName,
            auditorId, auditorName,
            Core.Enums.TaskStatus.Auditing.ToString(),
            Core.Enums.TaskStatus.Created.ToString());

        return MapToDto(task);
    }

    public async Task DeleteAsync(Guid taskId)
    {
        await using var db = new XcmTripleDbContext();
        var task = await db.DetectionTasks.FindAsync(taskId)
            ?? throw new InvalidOperationException($"Task {taskId} not found");

        if (task.Status == Core.Enums.TaskStatus.Running)
            throw new InvalidOperationException("Cannot delete a running task");

        task.DeleteFlag = true;
        task.UpdatedAt = DateTime.UtcNow;
        await db.SaveChangesAsync();
    }
}