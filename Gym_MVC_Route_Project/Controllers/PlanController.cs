using Gym_MVC_Route_Project.Repositories.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Gym_MVC_Route_Project.Controllers
{
    public class PlanController : Controller
    {
        private readonly IPlanRepository _planRepository;

        public PlanController(IPlanRepository planRepository)
        {
            _planRepository = planRepository;
        }

        public async Task<IActionResult> Index(CancellationToken cancellationToken)
        {
            var plans = await _planRepository.GetAllAsync(cancellationToken);
            return View(plans);
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id, CancellationToken cancellationToken)
        {
            if (id <= 0)
            {
                return NotFound();
            }

            var plan = await _planRepository.GetPlanByIdAsync(id, cancellationToken);
            if (plan is null || !plan.IsActive)
            {
                return RedirectToAction(nameof(Index));
            }

            return View(plan);
        }
    }
}