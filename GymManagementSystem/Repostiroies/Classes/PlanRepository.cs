using GymManagementSystem.Contexts;
using GymManagementSystem.Entities;
using GymManagementSystem.Repostiroies.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Numerics;

namespace GymManagementSystem.Repostiroies.Classes
{
    public class PlanRepository : IPlanRepository
    {
        private readonly GymDbContext _dbContext;
        public PlanRepository(GymDbContext dbContext)
        {
            _dbContext = dbContext;
        }
        public async Task<IEnumerable<Plan>> GetAllAsync(bool tracking = false, CancellationToken ct = default)
        {
            if (tracking)
                return await _dbContext.Plans.ToListAsync(ct);

            return await _dbContext.Plans.AsNoTracking().ToListAsync(ct);

        }

        public async Task<Plan?> GetByIdAsync(int id, CancellationToken ct = default)
        {
            return await _dbContext.Plans.FindAsync( [id] , ct);
        }



        public async Task<int> UpdateAsync(CancellationToken ct = default)
        {
            
            return await _dbContext.SaveChangesAsync(ct);
        }
    }
}
