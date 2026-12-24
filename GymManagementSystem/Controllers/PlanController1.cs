using GymManagementSystem.Contexts;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GymManagementSystem.Controllers
{
    public class PlanController1 : Controller
    {
        private readonly GymDbContext dbContext = new GymDbContext();
        public async Task<IActionResult> Index(CancellationToken ct)
        {



            var plans = await dbContext.Plans.AsNoTracking().ToListAsync(ct);
            return View(plans);
        }
    }
}
