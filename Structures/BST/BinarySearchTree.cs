namespace OrbitNet_NetCore.Structures.BST;

public class BinarySearchTree
{
    private BstNode? root;

    public BinarySearchTree()
    {
        root = null;
    }

    public bool IsEmpty()
    {
        return root == null;
    }

    public BstNode? GetRoot()
    {
        return root;
    }

    // Inserta un nuevo nodo manteniendo el orden por ID.
    public bool Insert(string key, object data)
    {
        if (root == null)
        {
            root = new BstNode(key, data);
            return true;
        }

        return InsertRecursive(root, key, data);
    }

    private bool InsertRecursive(BstNode current, string key, object data)
    {
        int comparison = string.Compare(key, current.Key, StringComparison.OrdinalIgnoreCase);

        if (comparison == 0)
        {
            return false;
        }

        if (comparison < 0)
        {
            if (current.Left == null)
            {
                current.Left = new BstNode(key, data);
                return true;
            }

            return InsertRecursive(current.Left, key, data);
        }

        if (current.Right == null)
        {
            current.Right = new BstNode(key, data);
            return true;
        }

        return InsertRecursive(current.Right, key, data);
    }

    // Busca el dato asociado a una llave.
    public object? Search(string key)
    {
        BstNode? found = SearchNode(key);
        return found?.Data;
    }

    // Busca y retorna el nodo completo.
    public BstNode? SearchNode(string key)
    {
        return SearchNodeRecursive(root, key);
    }

    private BstNode? SearchNodeRecursive(BstNode? current, string key)
    {
        if (current == null)
        {
            return null;
        }

        int comparison = string.Compare(key, current.Key, StringComparison.OrdinalIgnoreCase);

        if (comparison == 0)
        {
            return current;
        }

        if (comparison < 0)
        {
            return SearchNodeRecursive(current.Left, key);
        }

        return SearchNodeRecursive(current.Right, key);
    }

    // Elimina un nodo del árbol.
    public bool Delete(string key)
    {
        bool deleted;
        root = DeleteRecursive(root, key, out deleted);
        return deleted;
    }

    private BstNode? DeleteRecursive(BstNode? current, string key, out bool deleted)
    {
        deleted = false;

        if (current == null)
        {
            return null;
        }

        int comparison = string.Compare(key, current.Key, StringComparison.OrdinalIgnoreCase);

        if (comparison < 0)
        {
            current.Left = DeleteRecursive(current.Left, key, out deleted);
            return current;
        }

        if (comparison > 0)
        {
            current.Right = DeleteRecursive(current.Right, key, out deleted);
            return current;
        }

        deleted = true;

        if (current.Left == null && current.Right == null)
        {
            return null;
        }

        if (current.Left == null)
        {
            return current.Right;
        }

        if (current.Right == null)
        {
            return current.Left;
        }

        // Reemplaza el nodo por el menor del subárbol derecho.
        BstNode minNode = FindMin(current.Right);

        current.Key = minNode.Key;
        current.Data = minNode.Data;

        current.Right = DeleteRecursive(current.Right, minNode.Key, out _);

        return current;
    }

    private BstNode FindMin(BstNode current)
    {
        while (current.Left != null)
        {
            current = current.Left;
        }

        return current;
    }
}