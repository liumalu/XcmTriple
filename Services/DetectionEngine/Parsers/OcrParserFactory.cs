using XcmTriple.Core.Enums;

namespace XcmTriple.Services.DetectionEngine.Parsers;

public class OcrParserFactory
{
    private readonly SemicolonOcrParser _semicolonParser = new();
    private readonly PipeDelimitedTextParser _pipeParser = new();

    public IOcrResultParser GetResultParser(OcrParserType parserType)
    {
        return parserType switch
        {
            OcrParserType.SemicolonDelimited => _semicolonParser,
            _ => _semicolonParser
        };
    }

    public IOcrTextParser GetTextParser(OcrParserType parserType)
    {
        return parserType switch
        {
            OcrParserType.SemicolonDelimited => _pipeParser,
            _ => _pipeParser
        };
    }
}