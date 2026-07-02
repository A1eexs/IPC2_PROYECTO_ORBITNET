using System.Text;
using OrbitNet_NetCore.Structures.OrthogonalMatrix;

namespace OrbitNet_NetCore.Services;

public class MatrixGraphvizService
{
    public string GenerateDot(OrthogonalMatrix matrix)
    {
        StringBuilder dot = new StringBuilder(); // construir el contenido del archivo DOT

        dot.AppendLine("digraph MatrixMemoryLayout {");

        // Configuracion del grafico
        dot.AppendLine("rankdir=TB;");
        dot.AppendLine("bgcolor=\"white\";");
        dot.AppendLine("splines=ortho;");
        dot.AppendLine("ranksep=0.75;");
        dot.AppendLine("nodesep=0.45;");

        // Estilo general de nodos.
        dot.AppendLine("node [shape=record, fontname=\"Consolas\", fontsize=9, margin=\"0.06,0.04\"];");

        // Estilo general de flechas.
        dot.AppendLine("edge [fontname=\"Consolas\", fontsize=8, arrowsize=0.6, penwidth=1.1];");

        // Nodo raíz de la estructura.
        dot.AppendLine("root [label=\"{OrbitNet|Memory Root}\", style=\"filled,rounded\", fillcolor=\"#EBEDEF\", color=\"#566573\"];");

        if (matrix.IsEmpty())
        {
            dot.AppendLine("empty [label=\"Matriz vacía\", style=\"filled,rounded\", fillcolor=\"#FADBD8\", color=\"#922B21\"];");
            dot.AppendLine("root -> empty;");
            dot.AppendLine("}");
            return dot.ToString();
        }

        GenerateColumnHeaders(dot, matrix); //Cabeceras de columnas
        GenerateRowHeaders(dot, matrix); //Cabeceras de filas
        GenerateMatrixNodes(dot, matrix);
        GenerateRanks(dot, matrix);
        GenerateHeaderConnections(dot, matrix);
        GenerateNodeConnections(dot, matrix);

        dot.AppendLine("}");

        return dot.ToString();
    }

    // Genera las cabeceras de columnas en la parte superior.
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

    // Genera las cabeceras de filas en el lado izquierdo.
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

    // Genera los nodos de datos de la matriz.
    private void GenerateMatrixNodes(StringBuilder dot, OrthogonalMatrix matrix)
    {
        HeaderNode? row = matrix.GetRowHeaders();

        while (row != null)
        {
            MatrixNode? current = row.Access;

            while (current != null)
            {
                // Determina el tipo de nodo para asignar su apariencia.
                string icon;
                string fillColor;
                string borderColor;
                // Información adicional que se mostrará en el nodo.
                string extraInfo;

                // Antenas
                if (current.NodeType == "ANTENNA")
                {
                    icon = "ANT";
                    fillColor = "#D6EAF8";
                    borderColor = "#21618C";

                    extraInfo = current.IpAddress;
                }
                // Satélites polares
                else if (current.Id.StartsWith("SAT-POL"))
                {
                    icon = "POL";
                    fillColor = "#E8DAEF";
                    borderColor = "#7D3C98";

                    extraInfo = current.Frequency;
                }
                // Satélites ecuatoriales
                else
                {
                    icon = "ECU";
                    fillColor = "#D5F5E3";
                    borderColor = "#239B56";

                    extraInfo = current.IpAddress;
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

    // Agrupa visualmente cada fila para que Graphviz la dibuje horizontalmente.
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

    // Conecta raíz, cabeceras de filas, cabeceras de columnas y sus accesos.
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

    // Conecta los nodos reales usando Right/Left y Down/Up.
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
                    dot.AppendLine($"{GetNodeName(current)} -> {GetNodeName(current.Right)} [dir=both, color=\"#1F618D\"];");
                }

                if (current.Down != null)
                {
                    dot.AppendLine($"{GetNodeName(current)} -> {GetNodeName(current.Down)} [dir=both, color=\"#7D3C98\", constraint=false];");
                }

                current = current.Right;
            }

            row = row.Next;
        }
    }

    // Nombre seguro para nodos de datos.
    private string GetNodeName(MatrixNode node)
    {
        return $"node_{SafeIndex(node.Row)}_{SafeIndex(node.Col)}";
    }


    // Nombre seguro para cabeceras de fila.
    private string GetRowHeaderName(int row)
    {
        return $"row_{SafeIndex(row)}";
    }

    // Nombre seguro para cabeceras de columna.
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

    // Limpia texto para evitar errores en Graphviz.
    private string Escape(string value)
    {
        return value
            .Replace("\\", "\\\\")
            .Replace("\"", "\\\"")
            .Replace("\n", "\\n")
            .Replace("\r", "");
    }
}