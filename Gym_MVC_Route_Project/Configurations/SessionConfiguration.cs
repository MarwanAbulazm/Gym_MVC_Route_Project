using Gym_MVC_Route_Project.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
namespace Gym_MVC_Route_Project.Configurations
{
    public class SessionConfiguration : IEntityTypeConfiguration<Sessions>
    {
        public void Configure(EntityTypeBuilder<Sessions> builder)
        {
            builder.Property(x => x.CreatedAt).HasDefaultValueSql("GETDATE()");
            builder.ToTable(t =>
            {
                t.HasCheckConstraint("Session_CapacityConstraint", "Capacity between 1 AND 25");
                t.HasCheckConstraint("Session_StartEndCheck", "EndTime>StartTime");
            });
            builder.HasOne(s => s.Trainer).
                WithMany(X => X.Sessions)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}