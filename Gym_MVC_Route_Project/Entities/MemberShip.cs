namespace Gym_MVC_Route_Project.Entities
{
    public class MemberShip: BaseEntity
    {
      //  id  there its very impotant
      // primary key from BaseEntity for this Entity for relation many to many between member and plan because one member can have many plans and one plan can have many members so instade of creating a primary  for each member and plan we will create a primary key for this entity and we will use it as a foreign key in member and plan entity to create a relation between them
        public DateTime StartDate { get; set;}
        public DateTime EndDate { get; set; }   
        public Member Member { get; set; }= default!;
         public int MemberId { get; set; }
        public Plan Plan { get; set; }= default!;
         public int PlanId { get; set; }
        public string Status => StartDate > DateTime.Now ? "Upcoming" : EndDate > DateTime.Now ? "Active" : "Expired";
    }
}
