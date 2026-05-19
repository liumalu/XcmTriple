using XcmTriple.Core.DTOs.Common;

namespace XcmTriple.Core.Interfaces;

public interface IDetectionStatisticsService
{
    Task<StatisticsResultDto> QueryAsync(StatisticsQueryRequest request);
    Task ExportAsync(StatisticsQueryRequest request, string filePath);
}

public class StatisticsQueryRequest
{
    public Guid? TaskId { get; set; }
    public Guid? ProductId { get; set; }
    public string? OperatorName { get; set; }
    public DateTime? StartTime { get; set; }
    public DateTime? EndTime { get; set; }
    public string GroupBy { get; set; } = "Day"; // Day / Task / Product
}

public class StatisticsResultDto
{
    public int TotalCount { get; set; }
    public int OkCount { get; set; }
    public int NgCount { get; set; }
    public double PassRate => TotalCount > 0 ? (double)OkCount / TotalCount * 100 : 0;
    public List<StatisticsGroupItem> Groups { get; set; } = new();
    public List<NgReasonItem> NgReasons { get; set; } = new();
}

public class StatisticsGroupItem
{
    public string GroupKey { get; set; } = "";
    public DateTime? GroupDate { get; set; }
    public int TotalCount { get; set; }
    public int OkCount { get; set; }
    public int NgCount { get; set; }
    public double PassRate { get; set; }
}

public class NgReasonItem
{
    public string RejectReason { get; set; } = "";
    public int Count { get; set; }
    public double Ratio { get; set; }
}