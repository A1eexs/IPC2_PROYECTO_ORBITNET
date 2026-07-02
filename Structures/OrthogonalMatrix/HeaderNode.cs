namespace OrbitNet_NetCore.Structures.OrthogonalMatrix;

public class HeaderNode
{
    // Índice de la fila o columna.
    public int Index { get; set; }

    // Siguiente cabecera del mismo tipo.
    public HeaderNode? Next { get; set; }

    // Primer nodo de datos conectado a esta cabecera.
    public MatrixNode? Access { get; set; }

    public HeaderNode(int index)
    {
        Index = index;
        Next = null;
        Access = null;
    }
}