using OrbitNet_NetCore.Models;
using OrbitNet_NetCore.Structures.AVL;
using OrbitNet_NetCore.Structures.BST;
using OrbitNet_NetCore.Structures.LogAudit;
using OrbitNet_NetCore.Structures.OrthogonalMatrix;

namespace OrbitNet_NetCore.Data;

public class OrbitNetMemoryStore
{
    public AvlTree SatellitesAvl { get; private set; }
    public BinarySearchTree SatellitesBst { get; private set; }
    public OrthogonalMatrix Matrix { get; private set; }
    public int NextEquatorialColumn { get; set; } = 1;
    public int NextPolarColumn { get; set; } = 1;
    public int NextAntennaColumn { get; set; } = 1;
    public LogAuditList LogAudit { get; private set; }
    public int CurrentTick { get; set; } = 0;
    public string LastRelayTraceText { get; set; } = string.Empty;
    public SimulationStepResult? LastSimulationResult { get; set; }
    public RelayTrace? LastRelayTrace { get; set; }
    public OrbitNetMemoryStore()
    {
        SatellitesAvl = new AvlTree();
        SatellitesBst = new BinarySearchTree();
        Matrix = new OrthogonalMatrix();
        LogAudit = new LogAuditList();
    }

    public void ClearAvl()
    {
        SatellitesAvl = new AvlTree();
    }

    public void ClearBst()
    {
        SatellitesBst = new BinarySearchTree();
    }

    public void ClearMatrix()
    {
        Matrix = new OrthogonalMatrix();
    }

    public void ClearAll()
    {
        ClearAvl();
        ClearMatrix();

        SatellitesBst = new BinarySearchTree();

        NextEquatorialColumn = 1;
        NextPolarColumn = 1;
        NextAntennaColumn = 1;
        CurrentTick = 0;
        LastRelayTraceText = string.Empty;
        LastSimulationResult = null;
        LastRelayTrace = null;
    }
}
