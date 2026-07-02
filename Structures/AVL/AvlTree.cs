using OrbitNet_NetCore.Models;
using System.Text;
using System.Net;

namespace OrbitNet_NetCore.Structures.AVL;

public class AvlTree
{
    private AvlNode? root;

    public AvlTree()
    {
        root = null;
    }

    public bool IsEmpty()
    {
        return root == null;
    }

    public bool Insert(Satellite satellite)
    {
        bool inserted = false;
        root = InsertRecursive(root, satellite, ref inserted);
        return inserted;
    }

    private AvlNode InsertRecursive(AvlNode? node, Satellite satellite, ref bool inserted)
    {
        if (node == null)
        {
            inserted = true;
            return new AvlNode(satellite);
        }

        int comparison = string.Compare(satellite.Id, node.Data.Id, StringComparison.Ordinal);

        if (comparison < 0)
        {
            node.Left = InsertRecursive(node.Left, satellite, ref inserted);
        }
        else if (comparison > 0)
        {
            node.Right = InsertRecursive(node.Right, satellite, ref inserted);
        }
        else
        {
            inserted = false;
            return node;
        }

        UpdateHeight(node);

        int balance = GetBalance(node);

        if (balance > 1 && string.Compare(satellite.Id, node.Left!.Data.Id, StringComparison.Ordinal) < 0)
        {
            return RotateRight(node);
        }

        if (balance < -1 && string.Compare(satellite.Id, node.Right!.Data.Id, StringComparison.Ordinal) > 0)
        {
            return RotateLeft(node);
        }

        if (balance > 1 && string.Compare(satellite.Id, node.Left!.Data.Id, StringComparison.Ordinal) > 0)
        {
            return RotateLeftRight(node);
        }

        if (balance < -1 && string.Compare(satellite.Id, node.Right!.Data.Id, StringComparison.Ordinal) < 0)
        {
            return RotateRightLeft(node);
        }

        return node;
    }

    public Satellite? Search(string id)
    {
        AvlNode? found = SearchRecursive(root, id);
        return found?.Data;
    }

    private AvlNode? SearchRecursive(AvlNode? node, string id)
    {
        if (node == null)
        {
            return null;
        }

        int comparison = string.Compare(id, node.Data.Id, StringComparison.Ordinal);

        if (comparison == 0)
        {
            return node;
        }

        if (comparison < 0)
        {
            return SearchRecursive(node.Left, id);
        }

        return SearchRecursive(node.Right, id);
    }

    private int GetHeight(AvlNode? node)
    {
        return node == null ? 0 : node.Height;
    }

    private int GetMax(int a, int b)
    {
        return a > b ? a : b;
    }

    private void UpdateHeight(AvlNode node)
    {
        node.Height = 1 + GetMax(GetHeight(node.Left), GetHeight(node.Right));
    }

    private int GetBalance(AvlNode? node)
    {
        return node == null ? 0 : GetHeight(node.Left) - GetHeight(node.Right);
    }

    private AvlNode RotateRight(AvlNode y)
    {
        AvlNode x = y.Left!;
        AvlNode? t2 = x.Right;

        x.Right = y;
        y.Left = t2;

        UpdateHeight(y);
        UpdateHeight(x);

        return x;
    }

    private AvlNode RotateLeft(AvlNode x)
    {
        AvlNode y = x.Right!;
        AvlNode? t2 = y.Left;

        y.Left = x;
        x.Right = t2;

        UpdateHeight(x);
        UpdateHeight(y);

        return y;
    }

    private AvlNode RotateLeftRight(AvlNode z)
    {
        z.Left = RotateLeft(z.Left!);
        return RotateRight(z);
    }

    private AvlNode RotateRightLeft(AvlNode z)
    {
        z.Right = RotateRight(z.Right!);
        return RotateLeft(z);
    }

    // Genera la representación ASCII del AVL.
    public string GetAsciiTree()
    {
        StringBuilder builder = new StringBuilder();
        BuildAsciiTree(root, "", true, builder);
        return builder.ToString();
    }

    private void BuildAsciiTree(
        AvlNode? node,
        string prefix,
        bool isTail,
        StringBuilder builder)
    {
        if (node == null)
        {
            return;
        }

        builder.Append(prefix);
        builder.Append(isTail ? "\\-- " : "|-- ");
        builder.Append(node.Data.Id);
        builder.Append(" | H:");
        builder.Append(node.Height);
        builder.Append(" | B:");
        builder.Append(GetBalance(node));
        builder.AppendLine();

        if (node.Left != null)
        {
            BuildAsciiTree(
                node.Left,
                prefix + (isTail ? "    " : "|   "),
                node.Right == null,
                builder
            );
        }

        if (node.Right != null)
        {
            BuildAsciiTree(
                node.Right,
                prefix + (isTail ? "    " : "|   "),
                true,
                builder
            );
        }
    }

    // Genera filas HTML para la vista de satélites.
    public string GenerateTableRowsHtml(
        string equatorialLabel,
        string polarLabel,
        string notAvailableLabel)
    {
        StringBuilder html = new StringBuilder();
        GenerateTableRowsHtmlRecursive(root, html, equatorialLabel, polarLabel, notAvailableLabel);
        return html.ToString();
    }

    private void GenerateTableRowsHtmlRecursive(
        AvlNode? node,
        StringBuilder html,
        string equatorialLabel,
        string polarLabel,
        string notAvailableLabel)
    {
        if (node == null)
        {
            return;
        }

        GenerateTableRowsHtmlRecursive(node.Left, html, equatorialLabel, polarLabel, notAvailableLabel);

        Satellite satellite = node.Data;

        html.AppendLine("<tr>");
        html.AppendLine($"<td><span class=\"orbit-id-badge\"><i class=\"bi bi-satellite\"></i>{WebUtility.HtmlEncode(satellite.Id)}</span></td>");
        html.AppendLine($"<td class=\"fw-semibold\">{WebUtility.HtmlEncode(satellite.Name)}</td>");

        if (satellite.Id.StartsWith("SAT-ECU"))
        {
            html.AppendLine($"<td><span class=\"orbit-type-badge orbit-type-badge-equatorial\"><i class=\"bi bi-globe2\"></i>{WebUtility.HtmlEncode(equatorialLabel)}</span></td>");
        }
        else
        {
            html.AppendLine($"<td><span class=\"orbit-type-badge orbit-type-badge-polar\"><i class=\"bi bi-stars\"></i>{WebUtility.HtmlEncode(polarLabel)}</span></td>");
        }

        html.AppendLine($"<td>{WebUtility.HtmlEncode(string.IsNullOrWhiteSpace(satellite.IpAddress) ? notAvailableLabel : satellite.IpAddress)}</td>");
        html.AppendLine($"<td>{WebUtility.HtmlEncode(string.IsNullOrWhiteSpace(satellite.Frequency) ? notAvailableLabel : satellite.Frequency)}</td>");
        html.AppendLine("</tr>");

        GenerateTableRowsHtmlRecursive(node.Right, html, equatorialLabel, polarLabel, notAvailableLabel);
    }

    // Elimina un satélite por ID y rebalancea el AVL.
    public bool Delete(string id)
    {
        bool deleted = false;

        root = DeleteRecursive(root, id, ref deleted);

        return deleted;
    }

    private AvlNode? DeleteRecursive(AvlNode? node, string id, ref bool deleted)
    {
        if (node == null)
        {
            return null;
        }

        int comparison = string.Compare(id, node.Data.Id, StringComparison.Ordinal);

        if (comparison < 0)
        {
            node.Left = DeleteRecursive(node.Left, id, ref deleted);
        }
        else if (comparison > 0)
        {
            node.Right = DeleteRecursive(node.Right, id, ref deleted);
        }
        else
        {
            deleted = true;

            if (node.Left == null)
            {
                return node.Right;
            }

            if (node.Right == null)
            {
                return node.Left;
            }

            // Caso con dos hijos: reemplaza por el menor del subárbol derecho.
            AvlNode minNode = FindMin(node.Right);

            node.Data = minNode.Data;

            node.Right = DeleteRecursive(node.Right, minNode.Data.Id, ref deleted);
        }

        UpdateHeight(node);

        return RebalanceAfterDelete(node);
    }

    private AvlNode FindMin(AvlNode node)
    {
        while (node.Left != null)
        {
            node = node.Left;
        }

        return node;
    }

    private AvlNode RebalanceAfterDelete(AvlNode node)
    {
        int balance = GetBalance(node);

        if (balance > 1)
        {
            if (GetBalance(node.Left) >= 0)
            {
                return RotateRight(node);
            }

            return RotateLeftRight(node);
        }

        if (balance < -1)
        {
            if (GetBalance(node.Right) <= 0)
            {
                return RotateLeft(node);
            }

            return RotateRightLeft(node);
        }

        return node;
    }
}
