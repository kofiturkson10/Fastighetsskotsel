using System.Text.Json.Serialization;

namespace Fastighetsskotsel.Api.Models;

[JsonConverter(typeof(JsonStringEnumConverter))]
public enum FaultStatus
{
    Open,
    InProgress,
    Resolved
}
