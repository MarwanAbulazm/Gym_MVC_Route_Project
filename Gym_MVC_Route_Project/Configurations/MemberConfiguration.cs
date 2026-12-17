using Gym_MVC_Route_Project.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
namespace Gym_MVC_Route_Project.Configurations
{
    public class MemberConfiguration : GymUserConfigurations<Member> , IEntityTypeConfiguration<Member>
    {
        public new void Configure(EntityTypeBuilder<Member> builder)   
        {
            builder.Property(X => X.CreatedAt).HasDefaultValueSql("GETDATE()").HasColumnName("JoinDate");
            base.Configure(builder);

        }
    }
}
