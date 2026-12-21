using Gym_MVC_Route_Project.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
namespace Gym_MVC_Route_Project.Configurations
{
    public class GymUserConfigurations<T> : IEntityTypeConfiguration<T> where T : GymUser // for not createing a table for the abstract class GymUser, we will use this configuration for all classes that inherit from GymUser
    {
        public void Configure(EntityTypeBuilder<T> builder)
        {
            builder.Property(X => X.Name).HasColumnType("varchar").HasMaxLength(50);
            builder.Property(X => X.Phone).HasColumnType("varchar").HasMaxLength(11);
            builder.HasIndex(X => X.Email).IsUnique();
            builder.HasIndex(X => X.Phone).IsUnique();
            //@gmail.com
            var entityName = typeof(T).Name;
            builder.ToTable(t =>
            {
                t.HasCheckConstraint($"{entityName}_Email_FormatCheck", "Email like '%_@_%._%'");
                t.HasCheckConstraint($"{entityName}_Phone_FormatCheck", "Len(Phone)=11 And (Phone like '010%' or Phone like '011%' or Phone like '012%' or Phone like '015%')");

            });

            builder.ComplexProperty(x => x.Address);

        }
    }
}