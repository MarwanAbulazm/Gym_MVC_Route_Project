using Gym_MVC_Route_Project.Data;
using Gym_MVC_Route_Project.Entities;
using Gym_MVC_Route_Project.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Gym_MVC_Route_Project.Repositories.Classes
{
    public class PlanRepository : IPlanRepository
    {
        private readonly GymDbContext _dbContext;

        public PlanRepository(GymDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<IEnumerable<Plan>> GetAllAsync(CancellationToken ct = default)
        {
            return await _dbContext.Plans.ToListAsync(ct);
        }

        public async Task<Plan?> GetPlanByIdAsync(int id, CancellationToken ct = default)
        {
            return await _dbContext.Plans.FirstOrDefaultAsync(p => p.Id == id, ct);
        }
    }
}