using System.Collections.Concurrent;
using Microsoft.EntityFrameworkCore;
using XcmTriple.Core.DTOs.Common;
using XcmTriple.Core.Enums;
using XcmTriple.Infrastructure.Data;

namespace XcmTriple.Infrastructure.Configuration;

public class ConfigurationManager : IConfigurationService
{
    private static readonly Lazy<ConfigurationManager> _instance = new(() => new ConfigurationManager());
    public static ConfigurationManager Instance => _instance.Value;

    private readonly ConcurrentDictionary<string, string> _cache = new();
    private readonly ConcurrentDictionary<string, Type> _typeCache = new();
    private bool _isInitialized;

    public event Action<string>? ConfigChanged;

    private ConfigurationManager() { }

    private void EnsureInitialized()
    {
        if (!_isInitialized)
        {
            LoadFromDatabase();
            _isInitialized = true;
        }
    }

    public T? GetConfig<T>(string key) where T : class
    {
        EnsureInitialized();
        if (_cache.TryGetValue(key, out var value))
        {
            if (typeof(T) == typeof(string))
            {
                return (T)(object)value;
            }
            return System.Text.Json.JsonSerializer.Deserialize<T>(value);
        }
        return null;
    }

    public string? GetConfig(string key)
    {
        EnsureInitialized();
        return _cache.TryGetValue(key, out var value) ? value : null;
    }

    public void SetConfig(string key, string value)
    {
        _cache[key] = value;
        ConfigChanged?.Invoke(key);
        Task.Run(() => SaveToDatabaseAsync(key, value));
    }

    public void SetConfig<T>(string key, T value) where T : class
    {
        var json = System.Text.Json.JsonSerializer.Serialize(value);
        SetConfig(key, json);
        _typeCache[key] = typeof(T);
    }

    public async Task<PagedResponse<ConfigurationDto>> GetAllConfigsAsync(PagedRequest request)
    {
        await using var db = new XcmTripleDbContext();
        var query = db.Configurations.AsQueryable();

        var totalCount = await query.CountAsync();
        var items = await query
            .Skip((request.PageIndex - 1) * request.PageSize)
            .Take(request.PageSize)
            .Select(c => new ConfigurationDto
            {
                Id = c.Id,
                Key = c.Key,
                Value = c.Value,
                ConfigType = c.ConfigType.ToString(),
                Description = c.Description
            })
            .ToListAsync();

        return new PagedResponse<ConfigurationDto>
        {
            Items = items,
            TotalCount = totalCount,
            PageIndex = request.PageIndex,
            PageSize = request.PageSize
        };
    }

    private void LoadFromDatabase()
    {
        try
        {
            using var db = new XcmTripleDbContext();
            var configs = db.Configurations.ToList();
            foreach (var config in configs)
            {
                _cache[config.Key] = config.Value;
            }
        }
        catch
        {
            // Database might not exist yet
        }
    }

    private async void SaveToDatabaseAsync(string key, string value)
    {
        try
        {
            await using var db = new XcmTripleDbContext();
            var config = await db.Configurations.FirstOrDefaultAsync(c => c.Key == key);
            if (config != null)
            {
                config.Value = value;
            }
            else
            {
                // Create new configuration if it doesn't exist
                db.Configurations.Add(new Core.Entities.Configuration
                {
                    Key = key,
                    Value = value,
                    ConfigType = ConfigType.System,
                    Description = $"Configuration: {key}"
                });
            }
            await db.SaveChangesAsync();
        }
        catch
        {
            // Log error but don't crash
        }
    }
}