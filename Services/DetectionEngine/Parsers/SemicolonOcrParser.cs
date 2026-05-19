namespace XcmTriple.Services.DetectionEngine.Parsers;

public class SemicolonOcrParser : IOcrResultParser
{
    public OcrParsedResult Parse(string rawOcrString)
    {
        if (string.IsNullOrWhiteSpace(rawOcrString))
            return OcrParsedResult.Fail("OCR string is empty");

        var parts = rawOcrString.Split(';');
        if (parts.Length < 4)
            return OcrParsedResult.Fail($"Expected 4 semicolon-separated parts, got {parts.Length}");

        var statusCode = parts[0].Trim();
        if (statusCode != "1")
            return OcrParsedResult.Fail($"OCR failed with status code: {statusCode}");

        if (!int.TryParse(parts[1].Trim(), out var charCount))
            return OcrParsedResult.Fail($"Invalid character count: {parts[1]}");

        var ocrText = parts[2].Trim();
        if (!double.TryParse(parts[3].Trim(), out var confidence))
            return OcrParsedResult.Fail($"Invalid confidence: {parts[3]}");

        return OcrParsedResult.Ok(charCount, ocrText, confidence);
    }
}