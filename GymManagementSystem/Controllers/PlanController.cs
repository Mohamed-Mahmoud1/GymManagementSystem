using GymManagementSystem.Contexts;
using GymManagementSystem.Repostiroies.Classes;
using GymManagementSystem.Repostiroies.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GymManagementSystem.Controllers
{
    public class PlanController : Controller
    {
        private readonly IPlanRepository _planRepo;
        public PlanController(IPlanRepository planRepo)
        {
            this._planRepo = planRepo;
        }

        public async Task<IActionResult> Index(CancellationToken ct)
        {
            var plans = await _planRepo.GetAllAsync(ct: ct);
            return View(plans);
        }

        public async Task<IActionResult> EditAsync(int id,CancellationToken ct)
        {
            if(id <= 0)
            {
                return RedirectToAction(nameof(Index));
            }

            var plan = await _planRepo.GetByIdAsync(id, ct);
            if(plan == null)
            {
                return RedirectToAction(nameof(Index));
            }
            return View(plan);
        }
    }
}
