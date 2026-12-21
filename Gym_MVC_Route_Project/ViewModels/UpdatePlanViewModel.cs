using System.ComponentModel.DataAnnotations;

namespace Gym_MVC_Route_Project.ViewModels
{
    public class UpdatePlanViewModel
    {
        [Display(Name = "Plan")]
        public string PlanName { get; set; } = default!;

        [Required(ErrorMessage = "Description is required")]
        [StringLength(200, MinimumLength = 5, ErrorMessage = "Description must be between 5 and 200 characters")]
        public string Description { get; set; } = default!;

        [Required(ErrorMessage = "Duration is required")]
        [Range(1, 365, ErrorMessage = "Duration must be between 1 and 365 days")]
        [Display(Name = "Duration (days)")]
        public int DurationInDays { get; set; }

        [Required(ErrorMessage = "Price is required")]
        [Range(0.01, 10000, ErrorMessage = "Price must be between 0.01 and 10000")]
        [Display(Name = "Price (EGP)")]
        public decimal Price { get; set; }
    }
}