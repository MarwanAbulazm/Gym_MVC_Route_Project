namespace Gym_MVC_Route_Project.Entities
{
    public class MemberShip
    {
        public DateTime StartDate { get; set;}
        public DateTime EndDate { get; set; }   

        public Member Member { get; set; }
    }
}
