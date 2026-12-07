using Gym_MVC_Route_Project.Enums;
namespace Gym_MVC_Route_Project.Entities
{
    public abstract class GymUser : BaseEntity
    {
        public string Name { get; set; }
        public string Email { get; set; }   
        public string Phone { get; set; }
        public DateTime ? DateOfBirth { get; set; }
        public Gender Gender { get; set; }
        public Address Address { get; set; }

    }
}
