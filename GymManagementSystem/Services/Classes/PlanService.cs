using GymManagementSystem.Repostiroies.Interfaces;
using GymManagementSystem.Services.Interfaces;
using GymManagementSystem.ViewModels.Plans;

namespace GymManagementSystem.Services.Classes
{
    public class PlanService : IPlanService
    {
        private readonly IPlanRepository _planRepo;
        public PlanService(IPlanRepository planRepo)
        {
            _planRepo = planRepo;
        }

        public async Task<bool> ChangeStatusAsync(int id, CancellationToken ct = default)
        {
            var plan = await _planRepo.GetByIdAsync(id, ct);
            if (plan is null)
            {
                return false;                 
            }
            plan.IsActive = !plan.IsActive;
            plan.UpdatedAt = DateTime.Now;
            return await _planRepo.UpdateAsync(ct) > 0;
        }

        public async Task<IEnumerable<PlanViewModel>> GetAllAsync(CancellationToken ct)
        {
            var plans = await _planRepo.GetAllAsync(ct: ct);
            var plansViewModel = plans.Select(P => new PlanViewModel()
            {
                Id = P.Id,
                Name = P.Name,
                Description = P.Description,
                Price = P.Price,
                DurationDays = P.DurationDays,
                IsActive = P.IsActive
            });
            return plansViewModel;
        }

        public async Task<UpdatePlanViewModel?> GetPlanToUpdateAsync(int id, CancellationToken ct = default)
        {
          
            var plan = await _planRepo.GetByIdAsync(id, ct);
            if (plan is null)
            {
                return null;
            }
            var planVM = new UpdatePlanViewModel()
            {
                PlanName = plan.Name,
                Description = plan.Description,
                DurationDays = plan.DurationDays,
                Price = plan.Price
            };
            return planVM;
        }

        public async Task<bool> UpdateAsync(int id, UpdatePlanViewModel model, CancellationToken ct = default)
        {
            var plan = await _planRepo.GetByIdAsync(id, ct);
            if (plan is null)
            {
                return false;
            }

            plan.Price = model.Price;
            plan.DurationDays = model.DurationDays;
            plan.Description = model.Description;
            plan.UpdatedAt = DateTime.Now;

            var result = await _planRepo.UpdateAsync(ct);
            return result > 0;
        }
    }
}
