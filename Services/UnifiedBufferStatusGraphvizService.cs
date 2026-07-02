using System.Text;
using OrbitNet_NetCore.Structures.Buffer;
using OrbitNet_NetCore.Structures.OrthogonalMatrix;

namespace OrbitNet_NetCore.Services;

public class UnifiedBufferStatusGraphvizService
{
    private const int BufferCapacity = 10;

    public string GenerateDot(OrthogonalMatrix matrix)
    {
        StringBuilder dot = new StringBuilder();

        dot.AppendLine("digraph UnifiedBufferStatus {");
        dot.AppendLine("rankdir=TB;");
        dot.AppendLine("bgcolor=\"white\";");
        dot.AppendLine("splines=false;");
        dot.AppendLine("node [shape=plain, fontname=\"Consolas\", fontsize=8];");

        if (matrix.IsEmpty())
        {
            dot.AppendLine(@"
dashboard [
    label=<
        <table border=""0"" cellborder=""1"" cellspacing=""0"" cellpadding=""10"" color=""#922B21"">
            <tr><td bgcolor=""#FADBD8""><b>Matriz vacía</b></td></tr>
        </table>
    >
];");
            dot.AppendLine("}");
            return dot.ToString();
        }

        dot.AppendLine("dashboard [");
        dot.AppendLine("label=<");
        dot.AppendLine("<table border=\"0\" cellborder=\"0\" cellspacing=\"18\" cellpadding=\"4\">");

        bool hasSatellites = false;
        int contador = 0;

        HeaderNode? rowHeader = matrix.GetRowHeaders();

        while (rowHeader != null)
        {
            MatrixNode? current = rowHeader.Access;

            while (current != null)
            {
                if (IsSatellite(current))
                {
                    hasSatellites = true;

                    if (contador % 4 == 0)
                    {
                        dot.AppendLine("<tr>");
                    }

                    dot.AppendLine("<td>");
                    dot.AppendLine(BuildSatelliteCard(current));
                    dot.AppendLine("</td>");

                    contador++;

                    if (contador % 4 == 0)
                    {
                        dot.AppendLine("</tr>");
                    }
                }

                current = current.Right;
            }

            rowHeader = rowHeader.Next;
        }

        if (contador % 4 != 0)
        {
            while (contador % 4 != 0)
            {
                dot.AppendLine("<td></td>");
                contador++;
            }

            dot.AppendLine("</tr>");
        }

        if (!hasSatellites)
        {
            dot.AppendLine(@"
<tr>
    <td>
        <table border=""0"" cellborder=""1"" cellspacing=""0"" cellpadding=""10"" color=""#B7950B"">
            <tr><td bgcolor=""#FEF9E7""><b>No hay satélites activos</b></td></tr>
        </table>
    </td>
</tr>");
        }

        dot.AppendLine("</table>");
        dot.AppendLine(">];");
        dot.AppendLine("}");

        return dot.ToString();
    }

    private string BuildSatelliteCard(MatrixNode satellite)
    {
        int count = satellite.Buffer.Count;
        int percentage = GetOccupationPercentage(count);

        string borderColor = GetBorderColor(count);
        string headerColor = GetHeaderColor(satellite);
        string barHtml = GetBarHtml(percentage);
        string messages = GetMessagesHtml(satellite.Buffer);

        return $@"
<table border=""0"" cellborder=""1"" cellspacing=""0"" cellpadding=""3"" color=""{borderColor}"">
    <tr>
        <td bgcolor=""{headerColor}"" colspan=""2"" width=""185"">
            <font color=""white"" point-size=""10""><b>{Html(satellite.Id)}</b></font>
        </td>
    </tr>
    <tr>
        <td colspan=""2"" width=""185"">
            <font point-size=""6"">{Html(satellite.Name)}</font>
        </td>
    </tr>
    <tr>
        <td width=""80""><font point-size=""7"">Pos</font></td>
        <td width=""105""><font point-size=""7"">[{satellite.Row},{satellite.Col}]</font></td>
    </tr>
    <tr>
        <td><font point-size=""7"">Ocupación</font></td>
        <td><font point-size=""7""><b>{count}/{BufferCapacity} - {percentage}%</b></font></td>
    </tr>
    <tr>
        <td colspan=""2"">{barHtml}</td>
    </tr>
    <tr>
        <td colspan=""2"">
            <font point-size=""7""><b>Mensajes por prioridad</b></font>
        </td>
    </tr>
    <tr>
        <td><font point-size=""7""><b>Prioridad</b></font></td>
        <td><font point-size=""7""><b>HexCode</b></font></td>
    </tr>
    {messages}
</table>";
    }

    private string GetMessagesHtml(BufferMensajes buffer)
    {
        if (buffer.Count == 0)
        {
            return @"
<tr>
    <td colspan=""2"" height=""35"">
        <font point-size=""7""><i>Sin mensajes</i></font>
    </td>
</tr>";
        }

        StringBuilder html = new StringBuilder();

        AbbNode[] messages = buffer.GetAllInOrder();

        int printed = 0;

        for (int i = messages.Length - 1; i >= 0; i--)
        {
            string priorityColor = GetPriorityTextColor(messages[i].Priority);

            html.AppendLine($@"
<tr>
    <td><font point-size=""7"" color=""{priorityColor}""><b>P{messages[i].Priority}</b></font></td>
    <td><font point-size=""7"">{Html(messages[i].HexCode)}</font></td>
</tr>");

            printed++;

            if (printed == 5)
            {
                break;
            }
        }

        if (messages.Length > 5)
        {
            html.AppendLine($@"
<tr>
    <td colspan=""2""><font point-size=""7"">... y {messages.Length - 5} más</font></td>
</tr>");
        }

        return html.ToString();
    }

    private string GetBarHtml(int percentage)
    {
        StringBuilder html = new StringBuilder();

        int filledCells = percentage / 10;
        string barColor = GetBarColor(percentage);

        html.Append(@"<table border=""0"" cellborder=""1"" cellspacing=""0"" cellpadding=""1""><tr>");

        for (int i = 1; i <= 10; i++)
        {
            if (i <= filledCells)
            {
                html.Append($@"<td bgcolor=""{barColor}"" width=""12""> </td>");
            }
            else
            {
                html.Append(@"<td bgcolor=""#EAECEE"" width=""12""> </td>");
            }
        }

        html.Append("</tr></table>");

        return html.ToString();
    }

    private bool IsSatellite(MatrixNode node)
    {
        return node.Id.StartsWith("SAT-");
    }

    private int GetOccupationPercentage(int count)
    {
        int percentage = count * 100 / BufferCapacity;

        if (percentage > 100)
        {
            return 100;
        }

        return percentage;
    }

    private string GetBarColor(int percentage)
    {
        if (percentage == 0) return "#D5DBDB";
        if (percentage <= 30) return "#27AE60";
        if (percentage <= 70) return "#F1C40F";

        return "#E74C3C";
    }

    private string GetBorderColor(int count)
    {
        if (count == 0) return "#5D6D7E";
        if (count <= 4) return "#239B56";
        if (count <= 7) return "#D68910";

        return "#C0392B";
    }

    private string GetHeaderColor(MatrixNode node)
    {
        if (node.Id.StartsWith("SAT-POL"))
        {
            return "#7D3C98";
        }

        return "#D68910";
    }

    private string GetPriorityTextColor(int priority)
    {
        if (priority == 5) return "#E74C3C";
        if (priority == 4) return "#E67E22";
        if (priority == 3) return "#2874A6";
        if (priority == 2) return "#239B56";

        return "#566573";
    }

    private string Html(string value)
    {
        return (value ?? "")
            .Replace("&", "&amp;")
            .Replace("\"", "&quot;")
            .Replace("<", "&lt;")
            .Replace(">", "&gt;");
    }
}