namespace XcmTriple.Services.DetectionEngine;

public class OcrParsedResult
{
    public bool IsSuccess { get; set; }
    public int CharacterCount { get; set; }
    public string OcrText { get; set; } = string.Empty;
    public double Confidence { get; set; }
    public string? ErrorMessage { get; set; }

    public static OcrParsedResult Fail(string error) => new()
    {
        IsSuccess = false,
        ErrorMessage = error
    };

    public static OcrParsedResult Ok(int charCount, string ocrText, double confidence) => new()
    {
        IsSuccess = true,
        CharacterCount = charCount,
        OcrText = ocrText,
        Confidence = confidence
    };
}