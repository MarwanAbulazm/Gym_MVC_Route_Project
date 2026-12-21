using System.ComponentModel.DataAnnotations;
using Gym_MVC_Route_Project.Enums;

namespace Gym_MVC_Route_Project.ViewModels
{
    public class CreateMemberViewModel : MemberFormViewModel, IValidatableObject
    {
        [Display(Name = "Full name")]
        [Required(ErrorMessage = "Name is required")]
        [StringLength(50, MinimumLength = 2, ErrorMessage = "Name must be between 2 and 50 characters")]
        [RegularExpression(@"^[A-Za-z ]+$", ErrorMessage = "Name can contain English letters and spaces only")]
        public string Name { get; set; } = default!;

        [Display(Name = "Date of birth")]
        [DataType(DataType.Date)]
        public DateTime? DateOfBirth { get; set; }

        [Required(ErrorMessage = "Gender is required")]
        public Gender? Gender { get; set; }

        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            if (DateOfBirth.HasValue && DateOfBirth.Value.Date > DateTime.Today)
            {
                yield return new ValidationResult("Date of birth can't be in the future", new[] { nameof(DateOfBirth) });
            }
        }
    }
}