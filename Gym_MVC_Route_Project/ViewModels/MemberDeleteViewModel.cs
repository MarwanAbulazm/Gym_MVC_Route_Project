namespace Gym_MVC_Route_Project.ViewModels
{
    public class MemberDeleteViewModel
    {
        public int Id { get; set; }
        public string Name { get; set; } = default!;
        public string Email { get; set; } = default!;
        public string Phone { get; set; } = default!;
        public string? PlanName { get; set; }
        public string? MembershipStatus { get; set; }
    }
}