using DemoAssign2.Enteties;

namespace DemoAssign2.Repositories.Interfaces
{
	public interface IPlanRepository
	{
	Task<IEnumerable<Plans>> GetAllAsync(CancellationToken ct = default);
		Task<Plans?> GetPlanByIdAsync(int id, CancellationToken ct = default);
		Task<int> UpdatedAsync(CancellationToken ct);
    }
}