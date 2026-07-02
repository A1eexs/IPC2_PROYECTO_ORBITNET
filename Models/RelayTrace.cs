namespace OrbitNet_NetCore.Models;

public class RelayTrace
{
    public string MessageId { get; set; } = "";
    public string EmitterId { get; set; } = "";
    public string DestinationIp { get; set; } = "";
    public string DestinationNode { get; set; } = "";
    public bool Relayed { get; set; }
    public int HopCount { get; set; }
}