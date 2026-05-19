namespace XcmTriple.Services.DetectionEngine.Parsers;

public class PipeDelimitedTextParser : IOcrTextParser
{
    private static readonly Dictionary<string, string> KeyMapping = new()
    {
        { "PD", "ProductionDate" },
        { "ED", "ExpiryDate" },
        { "BN", "BatchNumber" }
    };

    public ThreePeriodInfo Parse(string ocrText)
    {
        if (string.IsNullOrWhiteSpace(ocrText))
            return new ThreePeriodInfo();

        var result = new ThreePeriodInfo();
        var segments = ocrText.Split('|');

        foreach (var segment in segments)
        {
            var kv = segment.Split(':', 2);
            if (kv.Length != 2) continue;

            var key = kv[0].Trim();
            var value = kv[1].Trim();

            if (KeyMapping.TryGetValue(key, out var mappedKey))
            {
                switch (mappedKey)
                {
                    case "ProductionDate":
                        result.ProductionDate = value;
                        break;
                    case "ExpiryDate":
                        result.ExpiryDate = value;
                        break;
                    case "BatchNumber":
                        result.BatchNumber = value;
                        break;
                }
            }
        }

        return result;
    }
}