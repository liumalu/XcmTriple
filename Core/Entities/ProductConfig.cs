using XcmTriple.Core.Enums;

namespace XcmTriple.Core.Entities;

public class ProductConfig : BaseEntity
{
    public Guid ProductId { get; set; }
    public Product Product { get; set; } = null!;
    public ConfigType ConfigType { get; set; }
    public string ConfigJson { get; set; } = "{}";
    public bool IsActive { get; set; } = true;

    // VisionMaster 配置
    public string? AlgorithmPath { get; set; }
    public string? AlgorithmName { get; set; }

    // OCR 解析器配置
    public OcrParserType OcrParserType { get; set; } = OcrParserType.SemicolonDelimited;
}