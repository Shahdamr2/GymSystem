using GymSystem.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GymSystem.Configurations
{
    public class GymUserConfiguration
        : IEntityTypeConfiguration<GymUser>
    {
        public void Configure(EntityTypeBuilder<GymUser> builder)
        {
            builder.Property(x => x.Name).HasColumnType("varchar(50)").HasMaxLength(50).IsRequired();

            builder.Property(x => x.Phone).HasColumnType("varchar(11)").HasMaxLength(11).IsRequired();

            builder.Property(x => x.Email).HasColumnType("varchar(100)").HasMaxLength(100).IsRequired();

            builder.HasIndex(x => x.Phone).IsUnique();
            builder.HasIndex(x => x.Email).IsUnique();

            builder.ComplexProperty(x => x.Address);

            builder.ToTable(TB =>
            {
                TB.HasCheckConstraint("CheckEmail", "Email LIKE '%_@_%._%'");
                TB.HasCheckConstraint("CheckPhone", "len(Phone) = 11 And Phone LIKE '010%'or Phone LIKE '011%' or Phone LIKE '012%' or Phone LIKE '015%'");

            });
        }
    }
}