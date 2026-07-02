namespace OrbitNet_NetCore.Structures.OrthogonalMatrix;

using System.Text;
using System.Net;
public class OrthogonalMatrix
{
    // Cabeceras principales de la matriz ortogonal (acceso a los nodos)
    private HeaderNode? rowHeaders;
    private HeaderNode? columnHeaders;

    public OrthogonalMatrix()
    {
        rowHeaders = null;
        columnHeaders = null;
    }

    public bool IsEmpty()
    {
        return rowHeaders == null && columnHeaders == null;
    }

    public HeaderNode? GetRowHeaders()
    {
        return rowHeaders;
    }

    public HeaderNode? GetColumnHeaders()
    {
        return columnHeaders;
    }

    public MatrixNode? Search(int row, int col)
    {
        HeaderNode? rowHeader = SearchHeader(rowHeaders, row);

        if (rowHeader == null)
        {
            return null;
        }

        MatrixNode? current = rowHeader.Access;

        while (current != null)
        {
            if (current.Col == col)
            {
                return current;
            }

            current = current.Right;
        }

        return null;
    }

    public bool Insert(
        int row,
        int col,
        string id,
        string name,
        string nodeType,
        string ipAddress,
        string frequency)
    {
        if (Search(row, col) != null)
        {
            return false;
        }

        MatrixNode newNode = new MatrixNode(
            row,
            col,
            id,
            name,
            nodeType,
            ipAddress,
            frequency
        );

        HeaderNode rowHeader = GetOrCreateRowHeader(row);
        HeaderNode columnHeader = GetOrCreateColumnHeader(col);

        InsertInRow(rowHeader, newNode);
        InsertInColumn(columnHeader, newNode);

        return true;
    }

    // Rota una posicion hacia la derecha cada fila que representa una orbita.
    // Se relocalizan los nodos existentes para conservar su identidad y su buffer.
    // Las antenas no participan en la rotacion.
    public int RotateSatelliteOrbits()
    {
        int rotatedOrbits = 0;
        HeaderNode? rowHeader = rowHeaders;

        while (rowHeader != null)
        {
            HeaderNode? nextHeader = rowHeader.Next;

            if (RotateSatelliteRowRight(rowHeader))
            {
                rotatedOrbits++;
            }

            rowHeader = nextHeader;
        }

        return rotatedOrbits;
    }

    private bool RotateSatelliteRowRight(HeaderNode rowHeader)
    {
        int satelliteCount = 0;
        MatrixNode? current = rowHeader.Access;

        while (current != null)
        {
            if (current.NodeType == "SATELLITE")
            {
                satelliteCount++;
            }

            current = current.Right;
        }

        if (satelliteCount < 2)
        {
            return false;
        }

        MatrixNode[] satellites = new MatrixNode[satelliteCount];
        int[] columns = new int[satelliteCount];
        int index = 0;
        current = rowHeader.Access;

        while (current != null)
        {
            if (current.NodeType == "SATELLITE")
            {
                satellites[index] = current;
                columns[index] = current.Col;
                index++;
            }

            current = current.Right;
        }

        // Primero se desconectan todos para evitar colisiones intermedias.
        for (int i = 0; i < satelliteCount; i++)
        {
            Delete(satellites[i].Row, columns[i]);
        }

        for (int i = 0; i < satelliteCount; i++)
        {
            satellites[i].Col = columns[(i + 1) % satelliteCount];
            InsertExistingNode(satellites[i]);
        }

        return true;
    }

    private void InsertExistingNode(MatrixNode node)
    {
        node.Left = null;
        node.Right = null;
        node.Up = null;
        node.Down = null;

        HeaderNode rowHeader = GetOrCreateRowHeader(node.Row);
        HeaderNode columnHeader = GetOrCreateColumnHeader(node.Col);

        InsertInRow(rowHeader, node);
        InsertInColumn(columnHeader, node);
    }

    public bool Delete(int row, int col)
    {
        MatrixNode? node = Search(row, col);

        if (node == null)
        {
            return false;
        }

        // Reconectar punteros horizontales.
        if (node.Left != null)
        {
            node.Left.Right = node.Right;
        }
        else
        {
            HeaderNode? rowHeader = SearchHeader(rowHeaders, row);

            if (rowHeader != null)
            {
                rowHeader.Access = node.Right;
            }
        }

        if (node.Right != null)
        {
            node.Right.Left = node.Left;
        }

        // Reconectar punteros verticales.
        if (node.Up != null)
        {
            node.Up.Down = node.Down;
        }
        else
        {
            HeaderNode? columnHeader = SearchHeader(columnHeaders, col);

            if (columnHeader != null)
            {
                columnHeader.Access = node.Down;
            }
        }

        if (node.Down != null)
        {
            node.Down.Up = node.Up;
        }

        // Cortar referencias del nodo eliminado.
        node.Left = null;
        node.Right = null;
        node.Up = null;
        node.Down = null;

        return true;
    }

    // -------------------- Manejo de cabeceras --------------------

    private HeaderNode GetOrCreateRowHeader(int row)
    {
        HeaderNode? header = SearchHeader(rowHeaders, row);

        if (header != null)
        {
            return header;
        }

        HeaderNode newHeader = new HeaderNode(row);
        rowHeaders = InsertHeaderOrdered(rowHeaders, newHeader);

        return newHeader;
    }

    private HeaderNode GetOrCreateColumnHeader(int col)
    {
        HeaderNode? header = SearchHeader(columnHeaders, col);

        if (header != null)
        {
            return header;
        }

        HeaderNode newHeader = new HeaderNode(col);
        columnHeaders = InsertHeaderOrdered(columnHeaders, newHeader);

        return newHeader;
    }

    private HeaderNode? SearchHeader(HeaderNode? start, int index)
    {
        HeaderNode? current = start;

        while (current != null)
        {
            if (current.Index == index)
            {
                return current;
            }

            current = current.Next;
        }

        return null;
    }

    private HeaderNode InsertHeaderOrdered(HeaderNode? start, HeaderNode newHeader)
    {
        if (start == null)
        {
            return newHeader;
        }

        if (newHeader.Index < start.Index)
        {
            newHeader.Next = start;
            return newHeader;
        }

        HeaderNode current = start;

        while (current.Next != null && current.Next.Index < newHeader.Index)
        {
            current = current.Next;
        }

        newHeader.Next = current.Next;
        current.Next = newHeader;

        return start;
    }

    // -------------------- Inserción ortogonal --------------------

    // Punteros horizontales (izquierda y derecha)
    private void InsertInRow(HeaderNode rowHeader, MatrixNode newNode)
    {
        // Revisar si la fila está vacía
        if (rowHeader.Access == null)
        {
            rowHeader.Access = newNode;
            return;
        }

        MatrixNode current = rowHeader.Access;

        if (newNode.Col < current.Col)
        {
            newNode.Right = current;
            current.Left = newNode;
            rowHeader.Access = newNode;
            return;
        }

        while (current.Right != null && current.Right.Col < newNode.Col)
        {
            current = current.Right;
        }

        newNode.Right = current.Right;
        newNode.Left = current;

        if (current.Right != null)
        {
            current.Right.Left = newNode;
        }

        current.Right = newNode;
    }
    // Punteros verticales (Up y Down)
    private void InsertInColumn(HeaderNode columnHeader, MatrixNode newNode)
    {
        if (columnHeader.Access == null)
        {
            columnHeader.Access = newNode;
            return;
        }

        MatrixNode current = columnHeader.Access;

        if (newNode.Row < current.Row)
        {
            newNode.Down = current;
            current.Up = newNode;
            columnHeader.Access = newNode;
            return;
        }

        while (current.Down != null && current.Down.Row < newNode.Row)
        {
            current = current.Down;
        }

        newNode.Down = current.Down;
        newNode.Up = current;

        if (current.Down != null)
        {
            current.Down.Up = newNode;
        }

        current.Down = newNode;
    }

    // Buscar un nodo por su dirección IP
    public MatrixNode? SearchByIp(string ip)
    {
        HeaderNode? rowHeader = rowHeaders;

        while (rowHeader != null)
        {
            MatrixNode? current = rowHeader.Access;

            while (current != null)
            {
                if (current.IpAddress == ip)
                {
                    return current;
                }

                current = current.Right;
            }

            rowHeader = rowHeader.Next;
        }

        return null;
    }

    public MatrixNode? SearchById(string id)
    {
        HeaderNode? rowHeader = rowHeaders;

        while (rowHeader != null)
        {
            MatrixNode? current = rowHeader.Access;

            while (current != null)
            {
                if (current.Id == id)
                {
                    return current;
                }

                current = current.Right;
            }

            rowHeader = rowHeader.Next;
        }

        return null;
    }

    public MatrixNode? SearchAntennaByIp(string ip)
    {
        HeaderNode? rowHeader = rowHeaders;

        while (rowHeader != null)
        {
            MatrixNode? current = rowHeader.Access;

            while (current != null)
            {
                if (current.NodeType == "ANTENNA" && current.IpAddress == ip)
                {
                    return current;
                }

                current = current.Right;
            }

            rowHeader = rowHeader.Next;
        }

        return null;
    }

    // Genera opciones HTML para seleccionar satélites en el buffer.
    public string GenerateSatelliteOptionsHtml()
    {
        StringBuilder html = new StringBuilder();

        HeaderNode? rowHeader = rowHeaders;

        while (rowHeader != null)
        {
            MatrixNode? current = rowHeader.Access;

            while (current != null)
            {
                if (current.NodeType == "SATELLITE")
                {
                    html.AppendLine(
                        $"<option value=\"{current.Row},{current.Col}\">{current.Id} - {current.Name} [{current.Row},{current.Col}]</option>"
                    );
                }

                current = current.Right;
            }

            rowHeader = rowHeader.Next;
        }

        return html.ToString();
    }


    // -------------------------------------------------- Ingreso de nodos manuales --------------------------------------------------
    // Verifica si existe una antena con la IP indicada.
    public bool ExistsAntennaIp(string ipAddress)
    {
        HeaderNode? rowHeader = rowHeaders;

        while (rowHeader != null)
        {
            MatrixNode? current = rowHeader.Access;

            while (current != null)
            {
                if (current.NodeType == "ANTENNA" && current.IpAddress == ipAddress)
                {
                    return true;
                }

                current = current.Right;
            }

            rowHeader = rowHeader.Next;
        }

        return false;
    }

    // ID repetido
    public bool ExistsId(string id)
    {
        HeaderNode? row = rowHeaders;

        while (row != null)
        {
            MatrixNode? current = row.Access;

            while (current != null)
            {
                if (current.Id == id)
                {
                    return true;
                }

                current = current.Right;
            }

            row = row.Next;
        }

        return false;
    }

    // Ip repetida
    public bool ExistsIp(string ipAddress)
    {
        HeaderNode? rowHeader = rowHeaders;

        while (rowHeader != null)
        {
            MatrixNode? current = rowHeader.Access;

            while (current != null)
            {
                if (!string.IsNullOrWhiteSpace(current.IpAddress) &&
                    current.IpAddress == ipAddress)
                {
                    return true;
                }

                current = current.Right;
            }

            rowHeader = rowHeader.Next;
        }

        return false;
    }

    public bool ExistsFrequency(string frequency)
    {
        HeaderNode? rowHeader = rowHeaders;

        while (rowHeader != null)
        {
            MatrixNode? current = rowHeader.Access;

            while (current != null)
            {
                if (!string.IsNullOrWhiteSpace(current.Frequency) &&
                    current.Frequency == frequency)
                {
                    return true;
                }

                current = current.Right;
            }

            rowHeader = rowHeader.Next;
        }

        return false;
    }

    // Genera filas HTML para listar antenas
    public string GenerateAntennaRowsHtml(string notAvailableLabel)
    {
        StringBuilder html = new StringBuilder();

        HeaderNode? rowHeader = rowHeaders;

        while (rowHeader != null)
        {
            MatrixNode? current = rowHeader.Access;

            while (current != null)
            {
                if (current.NodeType == "ANTENNA")
                {
                    html.AppendLine("<tr>");
                    html.AppendLine($"<td><span class=\"orbit-id-badge\"><i class=\"bi bi-broadcast-pin\"></i>{WebUtility.HtmlEncode(current.Id)}</span></td>");
                    html.AppendLine($"<td class=\"fw-semibold\">{WebUtility.HtmlEncode(current.Name)}</td>");
                    html.AppendLine($"<td>{WebUtility.HtmlEncode(string.IsNullOrWhiteSpace(current.IpAddress) ? notAvailableLabel : current.IpAddress)}</td>");
                    html.AppendLine($"<td>{current.Row}</td>");
                    html.AppendLine($"<td>{current.Col}</td>");
                    html.AppendLine("</tr>");
                }

                current = current.Right;
            }

            rowHeader = rowHeader.Next;
        }

        return html.ToString();
    }

    // Metodo para buscar satelites por ID
    public MatrixNode? SearchSatelliteById(string satelliteId)
    {
        HeaderNode? rowHeader = rowHeaders;

        while (rowHeader != null)
        {
            MatrixNode? current = rowHeader.Access;

            while (current != null)
            {
                if (current.Id == satelliteId && current.NodeType == "SATELLITE")
                {
                    return current;
                }

                current = current.Right;
            }

            rowHeader = rowHeader.Next;
        }

        return null;
    }
}
