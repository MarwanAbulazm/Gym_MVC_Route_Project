using Gym_MVC_Route_Project.Repositories.Interfaces;
using Gym_MVC_Route_Project.Services.Interfaces;
using Gym_MVC_Route_Project.ViewModels;

namespace Gym_MVC_Route_Project.Services.Implementation
{
    public class PlanService : IPlanService
    {
        private readonly IPlanRepository _planRepository;
        private readonly IMemberShipRepository _memberShipRepository;

        public PlanService(IPlanRepository planRepository, IMemberShipRepository memberShipRepository)
        {
            _planRepository = planRepository;
            _memberShipRepository = memberShipRepository;
        }

        public async Task<IEnumerable<PlanViewModel>> GetAllPlansAsync(CancellationToken cancellationToken = default)
        {
            var plans = await _planRepository.GetAllAsync(cancellationToken);

            var planViewModels = plans.Select(p => new PlanViewModel
            {
                Id = p.Id,
                Name = p.Name,
                Description = p.Description,
                DurationInDays = p.DurationInDays,
                Price = p.Price,
                IsActive = p.IsActive
            }).OrderBy(p => p.DurationInDays).ToList();

            return planViewModels;
        }

        public async Task<UpdatePlanViewModel?> GetPlanToUpdateAsync(int planId, CancellationToken cancellationToken = default)
        {
            var plan = await _planRepository.GetPlanByIdAsync(planId, cancellationToken);
            if (plan is null || !plan.IsActive)
            {
                return null;
            }

            if (await HasCurrentMemberShipsAsync(planId, cancellationToken))
            {
                return null;
            }

            return new UpdatePlanViewModel
            {
                PlanName = plan.Name,
                Description = plan.Description,
                Price = plan.Price,
                DurationInDays = plan.DurationInDays
            };
        }

        public async Task<bool> UpdatePlanAsync(int id, UpdatePlanViewModel model, CancellationToken cancellationToken = default)
        {
            var plan = await _planRepository.GetPlanByIdAsync(id, cancellationToken);
            if (plan is null || !plan.IsActive)
            {
                return false;
            }

            if (await HasCurrentMemberShipsAsync(id, cancellationToken))
            {
                return false;
            }

            plan.Description = model.Description;
            plan.Price = model.Price;
            plan.DurationInDays = model.DurationInDays;
            plan.UpdatedAt = DateTime.Now;

            return await _planRepository.UpdateAsync(cancellationToken) > 0;
        }

        public async Task<bool> ToggleActivationAsync(int planId, CancellationToken cancellationToken = default)
        {
            var plan = await _planRepository.GetPlanByIdAsync(planId, cancellationToken);
            if (plan is null)
            {
                return false;
            }

            if (plan.IsActive && await HasCurrentMemberShipsAsync(planId, cancellationToken))
            {
                return false;
            }

            plan.IsActive = !plan.IsActive;
            plan.UpdatedAt = DateTime.Now;

            return await _planRepository.UpdateAsync(cancellationToken) > 0;
        }

        private async Task<bool> HasCurrentMemberShipsAsync(int planId, CancellationToken cancellationToken)
        {
            return await _memberShipRepository.AnyAsync(
                m => m.PlanId == planId && m.EndDate > DateTime.Now,
                cancellationToken);
        }
    }
}