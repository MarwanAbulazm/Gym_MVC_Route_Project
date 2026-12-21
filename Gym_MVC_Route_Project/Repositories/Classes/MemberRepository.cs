using System.Linq.Expressions;
using Gym_MVC_Route_Project.Data;
using Gym_MVC_Route_Project.Entities;
using Gym_MVC_Route_Project.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Gym_MVC_Route_Project.Repositories.Classes
{
    public class MemberRepository : IMemberRepository
    {
        private readonly GymDbContext _dbContext;

        public MemberRepository(GymDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<IEnumerable<Member>> GetAllAsync(CancellationToken ct = default)
        {
            return await _dbContext.Members.AsNoTracking().OrderBy(m => m.Name).ToListAsync(ct);
        }

        public async Task<Member?> GetByIdAsync(int id, CancellationToken ct = default)
        {
            return await _dbContext.Members.FindAsync([id], ct);
        }

        public async Task<bool> AnyAsync(Expression<Func<Member, bool>> predicate, CancellationToken ct = default)
        {
            return await _dbContext.Members.AnyAsync(predicate, ct);
        }

        public async Task<int> AddAsync(Member member, CancellationToken ct = default)
        {
            try
            {
                await _dbContext.Members.AddAsync(member, ct);
                return await _dbContext.SaveChangesAsync(ct);
            }
            catch (DbUpdateException ex)
            {
                Console.WriteLine(ex);
                return 0;
            }
        }

        public async Task<int> UpdateAsync(CancellationToken ct = default)
        {
            try
            {
                return await _dbContext.SaveChangesAsync(ct);
            }
            catch (DbUpdateException ex)
            {
                Console.WriteLine(ex);
                return 0;
            }
        }

        public async Task<int> DeleteAsync(Member member, CancellationToken ct = default)
        {
            try
            {
                var memberShips = await _dbContext.MemberShips
                    .Where(ms => ms.MemberId == member.Id)
                    .ToListAsync(ct);

                _dbContext.MemberShips.RemoveRange(memberShips);
                _dbContext.Members.Remove(member);

                return await _dbContext.SaveChangesAsync(ct);
            }
            catch (DbUpdateException ex)
            {
                Console.WriteLine(ex);
                return 0;
            }
        }
    }
}