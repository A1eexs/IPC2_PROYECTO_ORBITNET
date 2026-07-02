namespace OrbitNet_NetCore.Models;

public class XmlLoadResult
{
    private bool success;
    private string message = string.Empty;
    private int satellitesCount;
    private int antennasCount;

    public XmlLoadResult()
    {
    }

    public XmlLoadResult(
        bool success,
        string message,
        int satellitesCount,
        int antennasCount)
    {
        this.success = success;
        this.message = message;
        this.satellitesCount = satellitesCount;
        this.antennasCount = antennasCount;
    }

    public bool Success
    {
        get { return success; }
        set { success = value; }
    }

    public string Message
    {
        get { return message; }
        set { message = value; }
    }

    public int SatellitesCount
    {
        get { return satellitesCount; }
        set { satellitesCount = value; }
    }

    public int AntennasCount
    {
        get { return antennasCount; }
        set { antennasCount = value; }
    }
}