using XcmTriple.Core.DTOs.Common;

namespace XcmTriple.Infrastructure.Configuration;

public interface IConfigurationService
{
    T? GetConfig<T>(string key) where T : class;
    string? GetConfig(string key);
    void SetConfig(string key, string value);
    void SetConfig<T>(string key, T value) where T : class;
    Task<PagedResponse<ConfigurationDto>> GetAllConfigsAsync(PagedRequest request);
    event Action<string>? ConfigChanged;
}

public class ConfigurationDto
{
    public Guid Id { get; set; }
    public string Key { get; set; } = string.Empty;
    public string Value { get; set; } = string.Empty;
    public string ConfigType { get; set; } = string.Empty;
    public string? Description { get; set; }
}