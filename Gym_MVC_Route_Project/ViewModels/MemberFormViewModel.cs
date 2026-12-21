using System.ComponentModel.DataAnnotations;

namespace Gym_MVC_Route_Project.ViewModels
{
    public abstract class MemberFormViewModel
    {
        [Required(ErrorMessage = "Email is required")]
        [StringLength(100, ErrorMessage = "Email can't exceed 100 characters")]
        [EmailAddress(ErrorMessage = "Enter a valid email address")]
        [RegularExpression(@"^[^@\s]+@[^@\s]+\.[^@\s]+$", ErrorMessage = "Enter a valid email address")]
        public string Email { get; set; } = default!;

        [Required(ErrorMessage = "Phone is required")]
        [RegularExpression(@"^01[0125][0-9]{8}$", ErrorMessage = "Phone must be 11 digits and start with 010, 011, 012 or 015")]
        public string Phone { get; set; } = default!;

        [Display(Name = "Building number")]
        [Range(1, 9000, ErrorMessage = "Building number must be between 1 and 9000")]
        public int BuildingNumber { get; set; }

        [Required(ErrorMessage = "Street is required")]
        [StringLength(100, MinimumLength = 2, ErrorMessage = "Street must be between 2 and 100 characters")]
        [RegularExpression(@"^[A-Za-z0-9\u0600-\u06FF ]+$", ErrorMessage = "Street can contain letters, numbers and spaces only")]
        public string Street { get; set; } = default!;

        [Required(ErrorMessage = "City is required")]
        [StringLength(100, MinimumLength = 2, ErrorMessage = "City must be between 2 and 100 characters")]
        [RegularExpression(@"^[A-Za-z0-9\u0600-\u06FF ]+$", ErrorMessage = "City can contain letters, numbers and spaces only")]
        public string City { get; set; } = default!;
    }
}