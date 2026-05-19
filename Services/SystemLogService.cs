using System.Text;
using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using XcmTriple.Core.DTOs.Common;
using XcmTriple.Core.Entities;
using XcmTriple.Core.Enums;
using XcmTriple.Core.Interfaces;
using XcmTriple.Infrastructure.Data;

namespace XcmTriple.Services;

public class SystemLogService : ISystemLogService
{
    public async Task LogAsync(Guid? userId, string action, string? details)
    {
        await using var db = new XcmTripleDbContext();
        var log = new SystemLog
        {
            UserId = userId,
            Action = action,
            Details = details,
            Timestamp = DateTime.UtcNow
        };
        db.SystemLogs.Add(log);
        await db.SaveChangesAsync();
    }

    public async Task LogAuditAsync(
        AuditActionType actionType,
        Guid? entityId,
        string? entityName,
        Guid? operatorId,
        string? operatorName,
        Guid? auditorId,
        string? auditorName,
        string? originalStatus,
        string? newStatus)
    {
        var details = JsonSerializer.Serialize(new
        {
            entityId,
            entityName,
            operatorId,
            operatorName,
            auditorId,
            auditorName,
            originalStatus,
            newStatus
        });
        await LogAsync(null, actionType.ToString(), details);
    }

    public async Task<PagedResponse<SystemLogDto>> QueryAsync(SystemLogQueryRequest request)
    {
        await using var db = new XcmTripleDbContext();
        var query = db.SystemLogs.Include(l => l.User).AsQueryable();

        if (request.UserId.HasValue)
            query = query.Where(l => l.UserId == request.UserId.Value);

        if (!string.IsNullOrEmpty(request.Action))
            query = query.Where(l => l.Action.Contains(request.Action));

        if (request.StartTime.HasValue)
            query = query.Where(l => l.Timestamp >= request.StartTime.Value);

        if (request.EndTime.HasValue)
            query = query.Where(l => l.Timestamp <= request.EndTime.Value);

        if (request.AuditActionType.HasValue)
        {
            var actionStr = request.AuditActionType.Value.ToString();
            query = query.Where(l => l.Action == actionStr);
        }

        var totalCount = await query.CountAsync();
        var items = await query
            .OrderByDescending(l => l.Timestamp)
            .Skip((request.PageIndex - 1) * request.PageSize)
            .Take(request.PageSize)
            .Select(l => new SystemLogDto
            {
                Id = l.Id,
                UserId = l.UserId,
                Username = l.User != null ? l.User.Username : null,
                Action = l.Action,
                Details = l.Details,
                Timestamp = l.Timestamp
            })
            .ToListAsync();

        if (request.EntityId.HasValue)
        {
            items = items.Where(i => i.Details != null && i.Details.Contains(request.EntityId.Value.ToString())).ToList();
        }

        return new PagedResponse<SystemLogDto>
        {
            Items = items,
            TotalCount = totalCount,
            PageIndex = request.PageIndex,
            PageSize = request.PageSize
        };
    }

    public async Task ExportAsync(DateTime start, DateTime end, string filePath)
    {
        await using var db = new XcmTripleDbContext();
        var logs = await db.SystemLogs
            .Include(l => l.User)
            .Where(l => l.Timestamp >= start && l.Timestamp <= end)
            .OrderByDescending(l => l.Timestamp)
            .ToListAsync();

        var sb = new StringBuilder();
        sb.AppendLine("Id,UserId,Username,Action,Details,Timestamp");
        foreach (var log in logs)
        {
            sb.AppendLine($"{log.Id},{log.UserId},{log.User?.Username},{log.Action},{log.Details},{log.Timestamp}");
        }

        await File.WriteAllTextAsync(filePath, sb.ToString());
    }
}