namespace XcmTriple.Services.DetectionEngine.Parsers;

public interface IOcrTextParser
{
    ThreePeriodInfo Parse(string ocrText);
}

public class ThreePeriodInfo
{
    public string ProductionDate { get; set; } = string.Empty;
    public string ExpiryDate { get; set; } = string.Empty;
    public string BatchNumber { get; set; } = string.Empty;
}