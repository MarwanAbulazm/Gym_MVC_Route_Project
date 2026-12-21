using System.Linq.Expressions;
using Gym_MVC_Route_Project.Entities;

namespace Gym_MVC_Route_Project.Repositories.Interfaces
{
    public interface IMemberShipRepository
    {
        Task<bool> AnyAsync(Expression<Func<MemberShip, bool>> predicate, CancellationToken ct = default);
        Task<MemberShip?> GetCurrentMemberShipAsync(int memberId, CancellationToken ct = default);
    }
}