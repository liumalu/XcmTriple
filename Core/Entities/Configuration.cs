using XcmTriple.Core.Enums;

namespace XcmTriple.Core.Entities;

public class Configuration : BaseEntity
{
    public string Key { get; set; } = string.Empty;
    public string Value { get; set; } = string.Empty;
    public ConfigType ConfigType { get; set; }
    public string? Description { get; set; }
}