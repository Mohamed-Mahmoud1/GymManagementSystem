using GymManagementSystem.Contexts;
using GymManagementSystem.Entities;
using GymManagementSystem.Repostiroies.Classes;
using GymManagementSystem.Repostiroies.Interfaces;
using GymManagementSystem.Services.Interfaces;
using GymManagementSystem.ViewModels.Plans;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GymManagementSystem.Controllers
{
    public class PlanController : Controller
    {
        private readonly IPlanService _planService;

        public PlanController(IPlanService planService)
        {
            _planService = planService;
        }

        public async Task<IActionResult> Index(CancellationToken ct)
        {
            var plansViewModel = await _planService.GetAllAsync(ct);
            return View(plansViewModel);

        }

        public async Task<IActionResult> Edit(int id,CancellationToken ct)
        {
            if(id <= 0)
            {
                TempData["ErrorMessage"] = "Invalid ld Value";
                return RedirectToAction(nameof(Index));
            }

            var plan = await _planService.GetPlanToUpdateAsync(id,ct);
            if(plan is null)
            {
                TempData[" ErrorMessage"] = "Plan not found";
                return RedirectToAction(nameof(Index)) ;
            }
       
            return View(plan);

           
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit([FromRoute] int id,UpdatePlanViewModel model, CancellationToken ct)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }



            var result = await _planService.UpdateAsync(id, model, ct);
            if (!result)
            {
                TempData[" ErrorMessage"] = "Plan not found";
                return RedirectToAction(nameof(Index));
            }

            TempData["SuccessMessage"] = "Plan updated successfully";
            return RedirectToAction(nameof(Index));
        }
        [HttpPost]
        public async Task<IActionResult> ToggleStatus(int id , CancellationToken ct)
        {
             var result = await  _planService.ChangeStatusAsync(id, ct);

            if(result)
                TempData["SuccessMessage"] = "Plan updated successfully";
            else
                TempData[" ErrorMessage"] = "Plan not found";

            return RedirectToAction(nameof(Index));
        }
    }
}
