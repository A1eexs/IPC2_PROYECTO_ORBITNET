using OrbitNet_NetCore.Models;

namespace OrbitNet_NetCore.Services;

public interface ISimulationEngine
{
    Task<SimulationStepResult> AdvanceAsync(int ticks);
}
