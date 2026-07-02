using System.Text.Json.Serialization;

namespace OrbitNet_NetCore.Models;

public class SimulationStepResult
{
    [JsonPropertyName("status")]
    public string Status { get; init; } = "Simulated";

    [JsonPropertyName("current_tick")]
    public int CurrentTick { get; init; }

    [JsonPropertyName("events_processed")]
    public int EventsProcessed { get; init; }

    [JsonPropertyName("details")]
    public string Details { get; init; } = string.Empty;
}
