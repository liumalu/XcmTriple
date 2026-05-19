using System.Text;
using Microsoft.EntityFrameworkCore;
using XcmTriple.Core.Entities;
using XcmTriple.Core.Enums;
using XcmTriple.Core.Interfaces;
using XcmTriple.Infrastructure.Data;

namespace XcmTriple.Services;

public class DetectionStatisticsService : IDetectionStatisticsService
{
    public async Task<StatisticsResultDto> QueryAsync(StatisticsQueryRequest request)
    {
        await using var db = new XcmTripleDbContext();
        var query = db.DetectionLogs
            .Include(l => l.Task).ThenInclude(t => t.Product)
            .AsQueryable();

        if (request.TaskId.HasValue)
            query = query.Where(l => l.TaskId == request.TaskId.Value);

        if (request.ProductId.HasValue)
            query = query.Where(l => l.Task.ProductId == request.ProductId.Value);

        if (!string.IsNullOrEmpty(request.OperatorName))
            query = query.Where(l => l.CreatedByName.Contains(request.OperatorName));

        if (request.StartTime.HasValue)
            query = query.Where(l => l.DetectionTime >= request.StartTime.Value);

        if (request.EndTime.HasValue)
            query = query.Where(l => l.DetectionTime <= request.EndTime.Value);

        var logs = await query.ToListAsync();

        var result = new StatisticsResultDto
        {
            TotalCount = logs.Count,
            OkCount = logs.Count(l => l.Result == DetectionResult.OK),
            NgCount = logs.Count(l => l.Result == DetectionResult.NG)
        };

        result.Groups = request.GroupBy switch
        {
            "Task" => logs.GroupBy(l => l.Task.Name)
                .Select(g => new StatisticsGroupItem
                {
                    GroupKey = g.Key,
                    TotalCount = g.Count(),
                    OkCount = g.Count(l => l.Result == DetectionResult.OK),
                    NgCount = g.Count(l => l.Result == DetectionResult.NG),
                    PassRate = g.Count() > 0 ? (double)g.Count(l => l.Result == DetectionResult.OK) / g.Count() * 100 : 0
                }).OrderBy(g => g.GroupKey).ToList(),
            "Product" => logs.GroupBy(l => l.Task.Product.Name)
                .Select(g => new StatisticsGroupItem
                {
                    GroupKey = g.Key,
                    TotalCount = g.Count(),
                    OkCount = g.Count(l => l.Result == DetectionResult.OK),
                    NgCount = g.Count(l => l.Result == DetectionResult.NG),
                    PassRate = g.Count() > 0 ? (double)g.Count(l => l.Result == DetectionResult.OK) / g.Count() * 100 : 0
                }).OrderBy(g => g.GroupKey).ToList(),
            _ => logs.GroupBy(l => l.DetectionTime.Date)
                .Select(g => new StatisticsGroupItem
                {
                    GroupKey = g.Key.ToString("yyyy-MM-dd"),
                    GroupDate = g.Key,
                    TotalCount = g.Count(),
                    OkCount = g.Count(l => l.Result == DetectionResult.OK),
                    NgCount = g.Count(l => l.Result == DetectionResult.NG),
                    PassRate = g.Count() > 0 ? (double)g.Count(l => l.Result == DetectionResult.OK) / g.Count() * 100 : 0
                }).OrderBy(g => g.GroupDate).ToList()
        };

        if (result.NgCount > 0)
        {
            result.NgReasons = logs.Where(l => l.Result == DetectionResult.NG && !string.IsNullOrEmpty(l.RejectReason))
                .GroupBy(l => l.RejectReason)
                .Select(g => new NgReasonItem
                {
                    RejectReason = g.Key,
                    Count = g.Count(),
                    Ratio = (double)g.Count() / result.NgCount * 100
                })
                .OrderByDescending(x => x.Count)
                .Take(10)
                .ToList();
        }

        return result;
    }

    public async Task ExportAsync(StatisticsQueryRequest request, string filePath)
    {
        var result = await QueryAsync(request);
        var sb = new StringBuilder();

        // Summary
        sb.AppendLine("汇总统计");
        sb.AppendLine($"总数量,{result.TotalCount}");
        sb.AppendLine($"合格数,{result.OkCount}");
        sb.AppendLine($"不合格数,{result.NgCount}");
        sb.AppendLine($"合格率,{result.PassRate:F2}%");
        sb.AppendLine();

        // NG reasons
        if (result.NgReasons.Count > 0)
        {
            sb.AppendLine("NG原因分布");
            sb.AppendLine("原因,数量,占比");
            foreach (var r in result.NgReasons)
                sb.AppendLine($"{EscapeCsv(r.RejectReason)},{r.Count},{r.Ratio:F2}%");
            sb.AppendLine();
        }

        // Grouped data
        sb.AppendLine("分组明细");
        sb.AppendLine("分组键,总数量,合格数,不合格数,合格率");
        foreach (var g in result.Groups)
            sb.AppendLine($"{EscapeCsv(g.GroupKey)},{g.TotalCount},{g.OkCount},{g.NgCount},{g.PassRate:F2}%");

        await File.WriteAllTextAsync(filePath, sb.ToString());
    }

    private static string EscapeCsv(string value) =>
        value.Contains(',') ? $"\"{value}\"" : value;
}