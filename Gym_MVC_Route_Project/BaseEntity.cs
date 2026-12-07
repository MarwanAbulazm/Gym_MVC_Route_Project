namespace Gym_MVC_Route_Project
{
    public abstract class BaseEntity
    {
        public int Id { get; set; }
        public DateTime ? CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime ? UpdatedAt { get; set; } = DateTime.UtcNow;
    }
}
