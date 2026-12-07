using Gym_MVC_Route_Project.Enums;

namespace Gym_MVC_Route_Project.Entities
{
    public class Trainer : GymUser
    {
        public DateTime HireDate { get; set; }
        public Specialties Specialties { get; set; }
        public ICollection<Sessions> Sessions { get; set; }=default!;
    }
}
