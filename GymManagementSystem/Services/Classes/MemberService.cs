using GymManagementSystem.Entities;
using GymManagementSystem.Repostiroies.Classes;
using GymManagementSystem.Repostiroies.Interfaces;
using GymManagementSystem.Services.Interfaces;
using GymManagementSystem.ViewModels.Members;
using Microsoft.EntityFrameworkCore;

namespace GymManagementSystem.Services.Classes
{
    public class MemberService : IMemberService
    {
        private readonly IMemberRepository _memberRepo;

        public MemberService(IMemberRepository memberRepo)
        {
            _memberRepo = memberRepo;
        }
        public async Task<IEnumerable<MemberViewModel>> GetAllMembersAsync(CancellationToken ct = default)
        {
            var members = await _memberRepo.GetAllAsync(ct: ct);

            var membersVM= members.Select(M => new MemberViewModel()
            {
                Id = M.Id,
                Name = M.Name,
                Email = M.Email,
                Phone = M.Phone,
                Gender = M.Gender.ToString()
            });
            return membersVM;
        }

        public async Task<MemberDetaiIsViewModel?> GetMemberDetaiIsAsync(int id, CancellationToken ct = default)
        {
            var member = await _memberRepo.GetMemberWithActiveAndUpcomingMembershipsAsync(id, ct);
            if (member is null)
                return null;
            var memberVM = new MemberDetaiIsViewModel()
            {
                Id = member.Id,
                Name = member.Name,
                Email = member.Email,
                DateOfBirth = member.DateOfBirth.ToShortDateString(),
                Gender = member.Gender.ToString(),
                Address = $"{member.Adress.BuildingNumber}-{member.Adress.Street}-{member.Adress.City}",
                MembershipStatus = member.Memberships.FirstOrDefault()?.Status,
                MembershipStartDate = member.Memberships.FirstOrDefault()?.StartDate.ToShortDateString(),
                MembershipEndDate = member.Memberships.FirstOrDefault()?.EndDate.ToShortDateString(),
                PlanName = member.Memberships.FirstOrDefault()?.Plan.Name
                
            };

            return memberVM;
        }
    }
}
