using XcmTriple.Core.Interfaces;

namespace XcmTriple.Services.DetectionEngine;

public static class VisionMasterProtocol
{
    public const string Version = "1.0";

    public static string SerializeConfigCommand(VisionMasterConfigDto config)
    {
        return System.Text.Json.JsonSerializer.Serialize(new
        {
            type = "config",
            version = Version,
            data = config
        });
    }

    public static string SerializeStartCommand(Guid taskId)
    {
        return System.Text.Json.JsonSerializer.Serialize(new
        {
            type = "start",
            version = Version,
            taskId = taskId.ToString(),
            timestamp = DateTime.UtcNow
        });
    }

    public static string SerializeStopCommand(Guid taskId)
    {
        return System.Text.Json.JsonSerializer.Serialize(new
        {
            type = "stop",
            version = Version,
            taskId = taskId.ToString(),
            timestamp = DateTime.UtcNow
        });
    }

    public static string SerializeHeartbeat()
    {
        return System.Text.Json.JsonSerializer.Serialize(new
        {
            type = "heartbeat",
            version = Version,
            timestamp = DateTime.UtcNow
        });
    }
}