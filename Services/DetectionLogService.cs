using System.Threading.Channels;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Hosting;
using XcmTriple.Core.DTOs;
using XcmTriple.Core.DTOs.Common;
using XcmTriple.Core.Entities;
using XcmTriple.Core.Enums;
using XcmTriple.Core.Interfaces;
using XcmTriple.Infrastructure.Data;

namespace XcmTriple.Services;

public class DetectionLogService : BackgroundService, IDetectionLogService
{
    private readonly Channel<DetectionResultDto> _channel;

    public Channel<DetectionResultDto> LogQueue => _channel;

    public DetectionLogService()
    {
        _channel = Channel.CreateUnbounded<DetectionResultDto>(new UnboundedChannelOptions
        {
            SingleReader = true,
            SingleWriter = false
        });
    }

    public async Task EnqueueAsync(DetectionResultDto result)
    {
        await _channel.Writer.WriteAsync(result);
    }

    public async Task<PagedResponse<DetectionLogDto>> QueryAsync(DetectionLogQueryRequest request)
    {
        await using var db = new XcmTripleDbContext();
        var query = db.DetectionLogs.AsQueryable();

        if (request.TaskId.HasValue)
            query = query.Where(l => l.TaskId == request.TaskId.Value);

        if (!string.IsNullOrEmpty(request.Barcode))
            query = query.Where(l => l.Barcode.Contains(request.Barcode));

        if (!string.IsNullOrEmpty(request.Result))
            query = query.Where(l => l.Result.ToString() == request.Result);

        if (request.StartTime.HasValue)
            query = query.Where(l => l.DetectionTime >= request.StartTime.Value);

        if (request.EndTime.HasValue)
            query = query.Where(l => l.DetectionTime <= request.EndTime.Value);

        var totalCount = await query.CountAsync();
        var items = await query
            .OrderByDescending(l => l.DetectionTime)
            .Skip((request.PageIndex - 1) * request.PageSize)
            .Take(request.PageSize)
            .Select(l => new DetectionLogDto
            {
                Id = l.Id,
                TaskId = l.TaskId,
                Barcode = l.Barcode,
                DetectionTime = l.DetectionTime,
                Result = l.Result.ToString(),
                ImagePath = l.ImagePath,
                RejectReason = l.RejectReason
            })
            .ToListAsync();

        return new PagedResponse<DetectionLogDto>
        {
            Items = items,
            TotalCount = totalCount,
            PageIndex = request.PageIndex,
            PageSize = request.PageSize
        };
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        await foreach (var result in _channel.Reader.ReadAllAsync(stoppingToken))
        {
            try
            {
                await SaveToDatabaseAsync(result);
            }
            catch
            {
                // Log error but continue processing
            }
        }
    }

    private async Task SaveToDatabaseAsync(DetectionResultDto result)
    {
        await using var db = new XcmTripleDbContext();
        var log = new DetectionLog
        {
            TaskId = result.TaskId,
            Barcode = result.Barcode,
            DetectionTime = result.DetectionTime,
            Result = result.Result,
            ImagePath = result.ImagePath,
            RejectReason = result.RejectReason
        };
        db.DetectionLogs.Add(log);
        await db.SaveChangesAsync();

        // Update task statistics
        var task = await db.DetectionTasks.FindAsync(result.TaskId);
        if (task != null)
        {
            task.TotalCount++;
            if (result.Result == DetectionResult.OK)
                task.OkCount++;
            else
                task.NgCount++;
            await db.SaveChangesAsync();
        }
    }
}