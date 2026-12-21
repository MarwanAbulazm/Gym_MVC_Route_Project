using Gym_MVC_Route_Project.Services.Interfaces;
using Gym_MVC_Route_Project.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace Gym_MVC_Route_Project.Controllers
{
    public class PlanController : Controller
    {
        private readonly IPlanService _planService;

        public PlanController(IPlanService planService)
        {
            _planService = planService;
        }

        public async Task<IActionResult> Index(CancellationToken cancellationToken)
        {
            var planViewModels = await _planService.GetAllPlansAsync(cancellationToken);
            return View(planViewModels);
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id, CancellationToken cancellationToken)
        {
            if (id <= 0)
            {
                return NotFound();
            }

            var planViewModel = await _planService.GetPlanToUpdateAsync(id, cancellationToken);
            if (planViewModel is null)
            {
                TempData["ErrorMessage"] = "This plan can't be edited.";
                return RedirectToAction(nameof(Index));
            }

            return View(planViewModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit([FromRoute] int id, UpdatePlanViewModel updatedPlan, CancellationToken cancellationToken)
        {
            if (!ModelState.IsValid)
            {
                return View(updatedPlan);
            }

            var res = await _planService.UpdatePlanAsync(id, updatedPlan, cancellationToken);
            if (res)
            {
                TempData["SuccessMessage"] = "Plan updated successfully.";
                return RedirectToAction(nameof(Index));
            }

            ModelState.AddModelError(string.Empty, "Plan failed to update. It may be inactive or have active or upcoming memberships.");
            return View(updatedPlan);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ToggleStatus(int id, CancellationToken cancellationToken)
        {
            var res = await _planService.ToggleActivationAsync(id, cancellationToken);
            if (res)
            {
                TempData["SuccessMessage"] = "Plan status updated.";
            }
            else
            {
                TempData["ErrorMessage"] = "Couldn't change the plan status. A plan with active or upcoming memberships can't be deactivated.";
            }

            return RedirectToAction(nameof(Index));
        }
    }
}