using GymManagementSystem.Entities;

namespace GymManagementSystem.Repostiroies.Interfaces
{
    public interface IPlanRepository
    {
        Task<IEnumerable<Plan>> GetAllAsync(bool tracking = false, CancellationToken ct = default);
        Task<Plan?> GetByIdAsync(int id, CancellationToken ct = default);

        Task<int> UpdateAsync(CancellationToken ct = default);
    }
}
