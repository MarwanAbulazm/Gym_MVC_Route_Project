using Gym_MVC_Route_Project.ViewModels;

namespace Gym_MVC_Route_Project.Services.Interfaces
{
    public interface IPlanService
    {
        Task<IEnumerable<PlanViewModel>> GetAllPlansAsync(CancellationToken cancellationToken = default);
        Task<UpdatePlanViewModel?> GetPlanToUpdateAsync(int planId, CancellationToken cancellationToken = default);
        Task<bool> UpdatePlanAsync(int id, UpdatePlanViewModel model, CancellationToken cancellationToken = default);
        Task<bool> ToggleActivationAsync(int planId, CancellationToken cancellationToken = default);
    }
}