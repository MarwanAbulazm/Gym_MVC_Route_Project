using Gym_MVC_Route_Project.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
namespace Gym_MVC_Route_Project.Configurations
{
    public class PlanConfiguration : IEntityTypeConfiguration<Plan>
    {
        public void Configure(EntityTypeBuilder<Plan> builder)
        {
            builder.Property(x => x.CreatedAt).HasDefaultValueSql("GETDATE()");
            builder.Property(x => x.Price).HasPrecision(10, 2);
            builder.ToTable(t =>
            {
                t.HasCheckConstraint("DurationDays_check", "DurationInDays between 1 and 365");
            });
        }
    }
}