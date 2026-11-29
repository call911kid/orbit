using System.Text.Json.Serialization;

namespace Orbit.Common.Enums;

[JsonConverter(typeof(JsonStringEnumConverter))]
public enum DiscoveryOrigin
{
    System = 1,
    Agent = 2
}
