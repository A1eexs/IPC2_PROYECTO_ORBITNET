using OrbitNet_NetCore.Structures.Buffer;

namespace OrbitNet_NetCore.Structures.OrthogonalMatrix;

public class MatrixNode
{
    // Fila donde se encuentra el nodo dentro de la matriz.
    public int Row { get; set; }

    // Columna donde se encuentra el nodo dentro de la matriz.
    public int Col { get; set; }

    // Identificador único del satélite o antena.
    public string Id { get; set; }

    // Nombre del satélite o antena.
    public string Name { get; set; }

    // Tipo de nodo almacenado [SATELLITE o ANTENNA].
    public string NodeType { get; set; }

    // Dirección IP asociada al nodo.
    public string IpAddress { get; set; }

    // Frecuencia del satélite polar.
    // Para satélites ecuatoriales y antenas permanecerá vacía.
    public string Frequency { get; set; }

    // Buffer de mensajes interno de cada nodo
    public BufferMensajes Buffer { get; set; }

    // -------------------- Referencia hacia los otros nodos en la matriz ortogonal --------------------

    // Referencia al nodo superior.
    public MatrixNode? Up { get; set; }

    // Referencia al nodo inferior.
    public MatrixNode? Down { get; set; }

    // Referencia al nodo izquierdo.
    public MatrixNode? Left { get; set; }

    // Referencia al nodo derecho.
    public MatrixNode? Right { get; set; }

    public MatrixNode(
        int row,
        int col,
        string id,
        string name,
        string nodeType,
        string ipAddress,
        string frequency)
    {
        Row = row;
        Col = col;
        Id = id;
        Name = name;
        NodeType = nodeType;
        IpAddress = ipAddress;
        Frequency = frequency;

        // null hasta que sea conectado con otros nodos.
        Up = null;
        Down = null;
        Left = null;
        Right = null;

        Buffer = new BufferMensajes();
    }

    public string GetInfo()
    {
        return $"[{Row},{Col}] {NodeType} - ID: {Id}, IP: {IpAddress}, FREQ: {Frequency}";
    }
}