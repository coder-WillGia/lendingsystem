using System.Text.Json.Serialization;

namespace LendingSystem.Core.Modules.AppVersions.Domain.ValueObjects
{
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public enum AppPlatform
    {
        Android,
        Ios
    }
}
