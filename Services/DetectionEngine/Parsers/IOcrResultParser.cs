namespace XcmTriple.Services.DetectionEngine.Parsers;

public interface IOcrResultParser
{
    OcrParsedResult Parse(string rawOcrString);
}