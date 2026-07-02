using System.Text;
using System.Text.RegularExpressions;

namespace OrbitNet_NetCore.Structures.LogAudit;

public class LogAuditList
{
    private LogNode? head;
    private LogNode? tail;
    private int count;

    public LogNode? GetHead()
    {
        return head;
    }
    public int Count
    {
        get { return count; }
    }

    public bool IsEmpty
    {
        get { return head == null; }
    }

    public void WriteEvent(string severity, string msg)
    {
        LogNode newNode = new LogNode(severity, msg);

        if (IsEmpty)
        {
            head = newNode;
            tail = newNode;
        }
        else
        {
            tail!.Next = newNode;
            tail = newNode;
        }

        count++;
    }

    public LogNode? SearchLogRegex(string pattern)
    {
        if (string.IsNullOrWhiteSpace(pattern))
        {
            return head;
        }

        LogNode? resultHead = null;
        LogNode? resultTail = null;

        LogNode? current = head;

        while (current != null)
        {
            if (Regex.IsMatch(current.Message, pattern, RegexOptions.IgnoreCase) ||
                Regex.IsMatch(current.Severity, pattern, RegexOptions.IgnoreCase))
            {
                LogNode copyNode = new LogNode(current.Severity, current.Message);
                copyNode.Timestamp = current.Timestamp;

                if (resultHead == null)
                {
                    resultHead = copyNode;
                    resultTail = copyNode;
                }
                else
                {
                    resultTail!.Next = copyNode;
                    resultTail = copyNode;
                }
            }

            current = current.Next;
        }

        return resultHead;
    }

    public string GetAllLogs()
    {
        StringBuilder result = new StringBuilder();

        LogNode? current = head;

        while (current != null)
        {
            result.AppendLine(
                $"[{current.Timestamp:yyyy-MM-dd HH:mm:ss}] {current.Severity}: {current.Message}"
            );

            current = current.Next;
        }

        if (result.Length == 0)
        {
            return "No hay eventos registrados.";
        }

        return result.ToString();
    }

    public void Clear()
    {
        head = null;
        tail = null;
        count = 0;
    }
}