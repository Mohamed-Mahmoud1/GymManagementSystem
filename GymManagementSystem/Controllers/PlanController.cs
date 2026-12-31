using GymManagementSystem.Contexts;
using GymManagementSystem.Entities;
using GymManagementSystem.Repostiroies.Classes;
using GymManagementSystem.Repostiroies.Interfaces;
using GymManagementSystem.ViewModels.Plans;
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
            var plansViewModel = plans.Select(P => new PlanViewModel()
            {
                Id = P.Id,
                Name = P.Name,
                Description = P.Description,
                Price = P.Price,
                DurationDays = P.DurationDays,
                IsActive = P.IsActive
            });
            return View(plansViewModel);

        }

        public async Task<IActionResult> EditAsync(int id,CancellationToken ct)
        {
            if(id <= 0)
            {
                TempData["ErrorMessage"] = "Invalid ld Value";
                return RedirectToAction(nameof(Index));
            }

            var plan = await _planRepo.GetByIdAsync(id, ct);
            if(plan == null)
            {
                TempData[" ErrorMessage"] = "Plan not found";
                return RedirectToAction(nameof(Index)) ;
            }
            var planVM = new UpdatePlanViewModel()
            {
                PlanName = plan.Name,
                Description = plan.Description,
                DurationDays = plan.DurationDays,
                Price = plan.Price
            };
            return View(planVM);

           
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit([FromRoute] int id,UpdatePlanViewModel model, CancellationToken ct)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var plan = await _planRepo.GetByIdAsync(id, ct);
            if (plan is null)
            {
                TempData["ErrorMessage"] = "Plan not found";
                return RedirectToAction(nameof(Index));
            }

            plan.Price = model.Price;
            plan.DurationDays = model.DurationDays;
            plan.Description = model.Description;
            plan.UpdatedAt = DateTime.Now;

            var result = await _planRepo.UpdateAsync(ct);
            if (result == 0)
            {
                ModelState.AddModelError("", "Failed to update plan");
                return View(model);
            }

            TempData["SuccessMessage"] = "Plan updated successfully";
            return RedirectToAction(nameof(Index));
        }
    }
}
