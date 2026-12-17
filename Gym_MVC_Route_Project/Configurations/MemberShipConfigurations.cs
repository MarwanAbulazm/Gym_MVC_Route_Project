using Gym_MVC_Route_Project.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;  
namespace Gym_MVC_Route_Project.Configurations
{
    public class MemberShipConfigurations : IEntityTypeConfiguration<MemberShip>
    {
        public void Configure(EntityTypeBuilder<MemberShip> builder)
        {
            builder.HasKey(x => x.Id);

            builder.Property(x => x.CreatedAt).HasDefaultValueSql("GETDATE()");
            builder.HasOne(Ms => Ms.Plan)
                .WithMany(p => p.PlanSubscriptions)
                .HasForeignKey(Ms => Ms.PlanId)
                .OnDelete(DeleteBehavior.Restrict);


            builder.HasOne(Ms => Ms.Member)
                .WithMany(M => M.MemberShipSubscriptions)
                .HasForeignKey(Ms => Ms.MemberId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Ignore(x => x.Status);
        }
    }
}
