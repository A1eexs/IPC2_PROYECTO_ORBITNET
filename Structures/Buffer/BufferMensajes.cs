namespace OrbitNet_NetCore.Structures.Buffer;

public class BufferMensajes
{
    private AbbNode? root;

    public int Count { get; private set; }

    public BufferMensajes()
    {
        root = null;
        Count = 0;
    }

    public bool IsEmpty()
    {
        return root == null;
    }

    // Inserta un mensaje ordenado por prioridad
    // Mayor prioridad va a la derecha (se despacha primero)
    public void Enqueue(AbbNode packet)
    {
        root = InsertRecursive(root, packet);
        Count++;
    }

    private AbbNode InsertRecursive(AbbNode? current, AbbNode packet)
    {
        if (current == null)
        {
            return packet;
        }

        if (packet.Priority <= current.Priority)
        {
            current.Left = InsertRecursive(current.Left, packet);
        }
        else
        {
            current.Right = InsertRecursive(current.Right, packet);
        }

        return current;
    }

    // Extrae y retorna el mensaje de mayor prioridad (nodo más a la derecha)
    public AbbNode? Dequeue()
    {
        if (root == null) return null;

        AbbNode? parent = null;
        AbbNode current = root;

        while (current.Right != null)
        {
            parent = current;
            current = current.Right;
        }

        if (parent == null)
        {
            root = current.Left;
        }
        else
        {
            parent.Right = current.Left;
        }

        Count--;
        current.Left = null;
        current.Right = null;
        return current;
    }

    public AbbNode? Peek()
    {
        if (root == null)
        {
            return null;
        }

        AbbNode current = root;

        while (current.Right != null)
        {
            current = current.Right;
        }

        return current;
    }

    public AbbNode? GetRoot()
    {
        return root;
    }

    public AbbNode[] GetAllInOrder()
    {
        AbbNode[] result = new AbbNode[Count];
        int index = 0;

        FillDescending(root, result, ref index);

        return result;
    }

    private void FillDescending(AbbNode? current, AbbNode[] result, ref int index)
    {
        if (current == null)
        {
            return;
        }

        // Primero derecha (mayor prioridad)
        FillDescending(current.Right, result, ref index);

        result[index] = current;
        index++;

        // Luego izquierda (menor prioridad)
        FillDescending(current.Left, result, ref index);
    }

    public bool ExistsHexCode(string hexCode)
    {
        return ExistsHexCodeRecursive(root, hexCode);
    }

    private bool ExistsHexCodeRecursive(AbbNode? current, string hexCode)
    {
        if (current == null)
        {
            return false;
        }

        if (current.HexCode.Equals(hexCode, StringComparison.OrdinalIgnoreCase))
        {
            return true;
        }

        return ExistsHexCodeRecursive(current.Left, hexCode)
            || ExistsHexCodeRecursive(current.Right, hexCode);
    }

}
