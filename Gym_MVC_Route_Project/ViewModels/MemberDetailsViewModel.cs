using Gym_MVC_Route_Project.Enums;

namespace Gym_MVC_Route_Project.ViewModels
{
    public class MemberDetailsViewModel
    {
        public int Id { get; set; }
        public string Name { get; set; } = default!;
        public string Email { get; set; } = default!;
        public string Phone { get; set; } = default!;
        public Gender Gender { get; set; }
        public DateTime? DateOfBirth { get; set; }
        public string Address { get; set; } = default!;

        public string? PlanName { get; set; }
        public string? MembershipStatus { get; set; }
        public DateTime? MembershipStartDate { get; set; }
        public DateTime? MembershipEndDate { get; set; }
    }
}