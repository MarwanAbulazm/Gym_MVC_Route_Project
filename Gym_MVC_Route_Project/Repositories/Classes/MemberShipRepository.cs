using System.Linq.Expressions;
using Gym_MVC_Route_Project.Data;
using Gym_MVC_Route_Project.Entities;
using Gym_MVC_Route_Project.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Gym_MVC_Route_Project.Repositories.Classes
{
    public class MemberShipRepository : IMemberShipRepository
    {
        private readonly GymDbContext _dbContext;

        public MemberShipRepository(GymDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<bool> AnyAsync(Expression<Func<MemberShip, bool>> predicate, CancellationToken ct = default)
        {
            return await _dbContext.MemberShips.AnyAsync(predicate, ct);
        }

        public async Task<MemberShip?> GetCurrentMemberShipAsync(int memberId, CancellationToken ct = default)
        {
            var now = DateTime.Now;

            return await _dbContext.MemberShips
                .AsNoTracking()
                .Include(ms => ms.Plan)
                .Where(ms => ms.MemberId == memberId && ms.EndDate > now)
                .OrderBy(ms => ms.StartDate)
                .FirstOrDefaultAsync(ct);
        }
    }
}