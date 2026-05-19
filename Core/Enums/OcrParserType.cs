namespace XcmTriple.Core.Enums;

public enum OcrParserType
{
    /// <summary>
    /// 标准格式: "1;8;PD:2024-05-12|ED:2025-05-12|BN:A20240512;0.95"
    /// 分号分隔: OK状态;字符数;三期KeyValue;置信度
    /// </summary>
    SemicolonDelimited = 0
}