namespace OrbitNet_NetCore.Structures.Buffer;

public class AbbNode
{
    public string HexCode { get; set; }
    public string EmisorId { get; set; }
    public string DestIp { get; set; }
    public int Priority { get; set; }
    public string Content { get; set; }
    public AbbNode? Left { get; set; }
    public AbbNode? Right { get; set; }

    public AbbNode(string hexCode, string emisorId, string destIp, int priority, string content)
    {
        HexCode = hexCode;
        EmisorId = emisorId;
        DestIp = destIp;
        Priority = priority;
        Content = content;
        Left = null;
        Right = null;
    }
}