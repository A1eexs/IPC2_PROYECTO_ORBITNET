using System.Text;
using OrbitNet_NetCore.Structures.OrthogonalMatrix;
using OrbitNet_NetCore.Models;

namespace OrbitNet_NetCore.Services;

public class RelayRouteGraphvizService
{
    // Ruta del último mensaje procesado.
    private RelayTrace? currentRoute;

    // Matriz actual usada para calcular la ruta.
    private OrthogonalMatrix? currentMatrix;

    public string GenerateDot(OrthogonalMatrix matrix, RelayTrace? route)
    {
        currentRoute = route;
        currentMatrix = matrix;

        StringBuilder dot = new StringBuilder();

        dot.AppendLine("digraph MatrixMemoryLayout {");
        dot.AppendLine("rankdir=TB;");
        dot.AppendLine("bgcolor=\"white\";");
        dot.AppendLine("splines=ortho;");
        dot.AppendLine("ranksep=0.75;");
        dot.AppendLine("nodesep=0.45;");
        dot.AppendLine("node [shape=record, fontname=\"Consolas\", fontsize=9, margin=\"0.06,0.04\"];");
        dot.AppendLine("edge [fontname=\"Consolas\", fontsize=8, arrowsize=0.6, penwidth=1.1];");

        dot.AppendLine(
    "root [label=\"{OrbitNet|Relay Route Tracer}\", style=\"filled,rounded\", fillcolor=\"#EBEDEF\", color=\"#566573\"];"
);

        if (matrix.IsEmpty())
        {
            dot.AppendLine("empty [label=\"Matriz vacía\", style=\"filled,rounded\", fillcolor=\"#FADBD8\", color=\"#922B21\"];");
            dot.AppendLine("root -> empty;");
            dot.AppendLine("}");
            return dot.ToString();
        }

        GenerateColumnHeaders(dot, matrix);
        GenerateRowHeaders(dot, matrix);
        GenerateMatrixNodes(dot, matrix);
        GenerateRanks(dot, matrix);
        GenerateHeaderConnections(dot, matrix);
        GenerateNodeConnections(dot, matrix);

        dot.AppendLine("}");

        return dot.ToString();
    }

    private void GenerateColumnHeaders(StringBuilder dot, OrthogonalMatrix matrix)
    {
        HeaderNode? column = matrix.GetColumnHeaders();

        while (column != null)
        {
            dot.AppendLine($@"
{GetColumnHeaderName(column.Index)} [
    label=""Col {column.Index}"",
    style=""filled,rounded"",
    fillcolor=""#FCF3CF"",
    color=""#B7950B"",
    width=0.75,
    height=0.35
];");

            column = column.Next;
        }
    }

    private void GenerateRowHeaders(StringBuilder dot, OrthogonalMatrix matrix)
    {
        HeaderNode? row = matrix.GetRowHeaders();

        while (row != null)
        {
            dot.AppendLine($@"
{GetRowHeaderName(row.Index)} [
    label=""Fila {row.Index}"",
    style=""filled,rounded"",
    fillcolor=""#FADBD8"",
    color=""#C0392B"",
    width=0.75,
    height=0.35
];");

            row = row.Next;
        }
    }

    private void GenerateMatrixNodes(StringBuilder dot, OrthogonalMatrix matrix)
    {
        HeaderNode? row = matrix.GetRowHeaders();

        while (row != null)
        {
            MatrixNode? current = row.Access;

            while (current != null)
            {
                string icon;
                string fillColor;
                string borderColor;
                string extraInfo;

                if (current.NodeType == "ANTENNA")
                {
                    icon = "ANT";
                    fillColor = "#D6EAF8";
                    borderColor = "#21618C";
                    extraInfo = current.IpAddress;
                }
                else if (current.Id.StartsWith("SAT-POL"))
                {
                    icon = "POL";
                    fillColor = "#E8DAEF";
                    borderColor = "#7D3C98";
                    extraInfo = current.Frequency;
                }
                else
                {
                    icon = "ECU";
                    fillColor = "#D5F5E3";
                    borderColor = "#239B56";
                    extraInfo = current.IpAddress;
                }

                // Resaltar nodos que forman parte de la ruta.
                if (IsRouteNode(current))
                {
                    fillColor = "#2ECC71";
                    borderColor = "#1E8449";
                }

                dot.AppendLine($@"
{GetNodeName(current)} [
    label=""{{{{↑|↓}}|[{current.Row},{current.Col}]\n{icon}\n{Escape(current.Id)}\n{extraInfo}|{{←|→}}}}"",
    style=""filled,rounded"",
    fillcolor=""{fillColor}"",
    color=""{borderColor}"",
    width=1.35,
    height=0.5
];");

                current = current.Right;
            }

            row = row.Next;
        }
    }

    private void GenerateRanks(StringBuilder dot, OrthogonalMatrix matrix)
    {
        HeaderNode? row = matrix.GetRowHeaders();

        while (row != null)
        {
            dot.Append("{ rank=same; ");
            dot.Append(GetRowHeaderName(row.Index));
            dot.Append("; ");

            MatrixNode? current = row.Access;

            while (current != null)
            {
                dot.Append(GetNodeName(current));
                dot.Append("; ");
                current = current.Right;
            }

            dot.AppendLine("}");
            row = row.Next;
        }

        dot.Append("{ rank=same; root; ");

        HeaderNode? column = matrix.GetColumnHeaders();

        while (column != null)
        {
            dot.Append(GetColumnHeaderName(column.Index));
            dot.Append("; ");
            column = column.Next;
        }

        dot.AppendLine("}");
    }

    private void GenerateHeaderConnections(StringBuilder dot, OrthogonalMatrix matrix)
    {
        HeaderNode? firstRow = matrix.GetRowHeaders();
        HeaderNode? firstColumn = matrix.GetColumnHeaders();

        if (firstRow != null)
        {
            dot.AppendLine($"root -> {GetRowHeaderName(firstRow.Index)} [color=\"#C0392B\"];");
        }

        if (firstColumn != null)
        {
            dot.AppendLine($"root -> {GetColumnHeaderName(firstColumn.Index)} [color=\"#B7950B\"];");
        }

        HeaderNode? row = matrix.GetRowHeaders();

        while (row != null)
        {
            if (row.Next != null)
            {
                dot.AppendLine($"{GetRowHeaderName(row.Index)} -> {GetRowHeaderName(row.Next.Index)} [color=\"#C0392B\"];");
            }

            if (row.Access != null)
            {
                dot.AppendLine($"{GetRowHeaderName(row.Index)} -> {GetNodeName(row.Access)} [color=\"#C0392B\"];");
            }

            row = row.Next;
        }

        HeaderNode? column = matrix.GetColumnHeaders();

        while (column != null)
        {
            if (column.Next != null)
            {
                dot.AppendLine($"{GetColumnHeaderName(column.Index)} -> {GetColumnHeaderName(column.Next.Index)} [color=\"#B7950B\"];");
            }

            if (column.Access != null)
            {
                dot.AppendLine($"{GetColumnHeaderName(column.Index)} -> {GetNodeName(column.Access)} [color=\"#B7950B\", constraint=false];");
            }

            column = column.Next;
        }
    }

    private void GenerateNodeConnections(StringBuilder dot, OrthogonalMatrix matrix)
    {
        HeaderNode? row = matrix.GetRowHeaders();

        while (row != null)
        {
            MatrixNode? current = row.Access;

            while (current != null)
            {
                if (current.Right != null)
                {
                    if (IsRouteEdge(current, current.Right))
                    {
                        dot.AppendLine($"{GetNodeName(current)} -> {GetNodeName(current.Right)} [dir=both, color=\"#27AE60\", penwidth=4.0];");
                    }
                    else
                    {
                        dot.AppendLine($"{GetNodeName(current)} -> {GetNodeName(current.Right)} [dir=both, color=\"#1F618D\"];");
                    }
                }

                if (current.Down != null)
                {
                    if (IsRouteEdge(current, current.Down))
                    {
                        dot.AppendLine($"{GetNodeName(current)} -> {GetNodeName(current.Down)} [dir=both, color=\"#27AE60\", penwidth=4.0, constraint=false];");
                    }
                    else
                    {
                        dot.AppendLine($"{GetNodeName(current)} -> {GetNodeName(current.Down)} [dir=both, color=\"#7D3C98\", constraint=false];");
                    }
                }

                current = current.Right;
            }

            row = row.Next;
        }
    }

    private bool IsRouteNode(MatrixNode node)
    {
        MatrixNode? origen = GetRouteOrigin();
        MatrixNode? destino = GetRouteDestination();

        if (origen == null || destino == null)
        {
            return false;
        }

        if (node.Id == origen.Id || node.Id == destino.Id)
        {
            return true;
        }

        int primeraColumnaOrigen = GetFirstColumnInRow(origen.Row);
        int primeraColumnaDestino = GetFirstColumnInRow(destino.Row);

        // Marcar tramo horizontal desde el emisor hacia el primer nodo de su fila.
        if (node.Row == origen.Row &&
            IsColumnBetween(node.Col, primeraColumnaOrigen, origen.Col))
        {
            return true;
        }

        // Marcar primer nodo de cada fila intermedia.
        if (node.Row != origen.Row &&
            node.Row != destino.Row &&
            IsRowBetween(node.Row, origen.Row, destino.Row) &&
            IsFirstNodeInRow(node))
        {
            return true;
        }

        // Marcar tramo horizontal en la fila destino hasta llegar al receptor.
        if (node.Row == destino.Row &&
            IsColumnBetween(node.Col, primeraColumnaDestino, destino.Col))
        {
            return true;
        }

        return false;
    }

    private bool IsRouteEdge(MatrixNode from, MatrixNode to)
    {
        return IsRouteNode(from) && IsRouteNode(to);
    }

    private MatrixNode? GetRouteOrigin()
    {
        if (currentMatrix == null || currentRoute == null)
        {
            return null;
        }

        return currentMatrix.SearchSatelliteById(currentRoute.EmitterId);
    }

    private MatrixNode? GetRouteDestination()
    {
        if (currentMatrix == null || currentRoute == null)
        {
            return null;
        }

        return currentMatrix.SearchAntennaByIp(currentRoute.DestinationIp);
    }

    private bool IsRowBetween(int row, int startRow, int endRow)
    {
        if (startRow <= endRow)
        {
            return row >= startRow && row <= endRow;
        }

        return row <= startRow && row >= endRow;
    }

    private bool IsColumnBetween(int col, int startCol, int endCol)
    {
        if (startCol <= endCol)
        {
            return col >= startCol && col <= endCol;
        }

        return col <= startCol && col >= endCol;
    }

    private bool IsFirstNodeInRow(MatrixNode node)
    {
        if (currentMatrix == null)
        {
            return false;
        }

        HeaderNode? row = currentMatrix.GetRowHeaders();

        while (row != null)
        {
            if (row.Index == node.Row)
            {
                return row.Access != null && row.Access.Row == node.Row && row.Access.Col == node.Col;
            }

            row = row.Next;
        }

        return false;
    }

    private int GetFirstColumnInRow(int rowIndex)
    {
        if (currentMatrix == null)
        {
            return 0;
        }

        HeaderNode? row = currentMatrix.GetRowHeaders();

        while (row != null)
        {
            if (row.Index == rowIndex && row.Access != null)
            {
                return row.Access.Col;
            }

            row = row.Next;
        }

        return 0;
    }

    private string GetNodeName(MatrixNode node)
    {
        return $"node_{SafeIndex(node.Row)}_{SafeIndex(node.Col)}";
    }

    private string GetRowHeaderName(int row)
    {
        return $"row_{SafeIndex(row)}";
    }

    private string GetColumnHeaderName(int col)
    {
        return $"col_{SafeIndex(col)}";
    }

    private string SafeIndex(int value)
    {
        if (value < 0)
        {
            return $"neg{Math.Abs(value)}";
        }

        return value.ToString();
    }

    private string Escape(string value)
    {
        return value
            .Replace("\\", "\\\\")
            .Replace("\"", "\\\"")
            .Replace("\n", "\\n")
            .Replace("\r", "");
    }
    // para saltos
    public int CountRouteHops(OrthogonalMatrix matrix, RelayTrace? route)
    {
        currentRoute = route;
        currentMatrix = matrix;

        int nodosRuta = 0;

        HeaderNode? row = matrix.GetRowHeaders();

        while (row != null)
        {
            MatrixNode? current = row.Access;

            while (current != null)
            {
                if (IsRouteNode(current))
                {
                    nodosRuta++;
                }

                current = current.Right;
            }

            row = row.Next;
        }

        if (nodosRuta <= 1)
        {
            return 0;
        }

        return nodosRuta - 1;
    }
}
