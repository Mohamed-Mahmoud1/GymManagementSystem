using GymManagementSystem.Entities;
using GymManagementSystem.ViewModels.Members;

namespace GymManagementSystem.Services.Interfaces
{
    public interface IMemberService
    {
        Task<IEnumerable<MemberViewModel>> GetAllMembersAsync(CancellationToken ct = default);
        Task<MemberDetaiIsViewModel?> GetMemberDetaiIsAsync(int id, CancellationToken ct = default);
    }
}
