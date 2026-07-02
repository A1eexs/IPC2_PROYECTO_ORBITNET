namespace OrbitNet_NetCore.Structures.BST;

public class BstNode
{
    // Llave utilizada para mantener el orden del árbol.
    public string Key { get; set; }

    // Objeto asociado al nodo.
    public object Data { get; set; }

    // Referencias a los hijos izquierdo y derecho.
    public BstNode? Left { get; set; }
    public BstNode? Right { get; set; }

    public BstNode(string key, object data)
    {
        Key = key;
        Data = data;

        Left = null;
        Right = null;
    }
}