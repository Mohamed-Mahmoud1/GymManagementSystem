using GymManagementSystem.Entities;

namespace GymManagementSystem.Repostiroies.Interfaces
{
    public interface IMemberRepository
    {
        Task<IEnumerable<Member>> GetAllAsync(bool withTracking = false, CancellationToken ct= default);
        Task<Member?> GetMemberWithActiveAndUpcomingMembershipsAsync(int id, CancellationToken ct = default);

    }
}
