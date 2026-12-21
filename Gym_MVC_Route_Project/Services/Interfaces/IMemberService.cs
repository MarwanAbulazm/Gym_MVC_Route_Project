using Gym_MVC_Route_Project.ViewModels;

namespace Gym_MVC_Route_Project.Services.Interfaces
{
    public interface IMemberService
    {
        Task<IEnumerable<MemberViewModel>> GetAllMembersAsync(CancellationToken cancellationToken = default);
        Task<MemberDetailsViewModel?> GetMemberDetailsAsync(int id, CancellationToken cancellationToken = default);
        Task<ServiceResult> CreateMemberAsync(CreateMemberViewModel model, CancellationToken cancellationToken = default);
        Task<UpdateMemberViewModel?> GetMemberToUpdateAsync(int id, CancellationToken cancellationToken = default);
        Task<ServiceResult> UpdateMemberAsync(int id, UpdateMemberViewModel model, CancellationToken cancellationToken = default);
        Task<MemberDeleteViewModel?> GetMemberToDeleteAsync(int id, CancellationToken cancellationToken = default);
        Task<ServiceResult> DeleteMemberAsync(int id, CancellationToken cancellationToken = default);
    }
}