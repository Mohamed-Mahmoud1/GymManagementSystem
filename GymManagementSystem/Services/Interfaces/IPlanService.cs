using GymManagementSystem.ViewModels.Plans;

namespace GymManagementSystem.Services.Interfaces
{
    public interface IPlanService
    {
        Task<IEnumerable<PlanViewModel>> GetAllAsync(CancellationToken ct);
        Task<UpdatePlanViewModel?> GetPlanToUpdateAsync(int id,CancellationToken ct = default);
        Task<bool> UpdateAsync(int id,UpdatePlanViewModel model,CancellationToken ct = default);
        Task<bool> ChangeStatusAsync(int id,CancellationToken ct = default);
         
    }
}
