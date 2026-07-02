using OrbitNet_NetCore.Models;

namespace OrbitNet_NetCore.Structures.AVL;

public class AvlNode
{
    public Satellite Data { get; set; }

    public AvlNode? Left { get; set; }

    public AvlNode? Right { get; set; }

    public int Height { get; set; }

    public AvlNode(Satellite data)
    {
        Data = data;
        Left = null;
        Right = null;
        Height = 1;
    }
}