namespace OrbitNet_NetCore.Structures.LogAudit;

public class LogNode
{
    public DateTime Timestamp { get; set; }
    public string Severity { get; set; }
    public string Message { get; set; }
    public LogNode? Next { get; set; }

    public LogNode(string severity, string message)
    {
        Timestamp = DateTime.Now;
        Severity = severity;
        Message = message;
        Next = null;
    }
}