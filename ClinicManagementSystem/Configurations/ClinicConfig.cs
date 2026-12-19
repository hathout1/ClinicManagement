using ClinicManagementSystem.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ClinicManagementSystem.Configurations
{
    public class ClinicConfig : IEntityTypeConfiguration<Clinic>
    {
        public void Configure(EntityTypeBuilder<Clinic> builder)
        {
            builder.Property(C => C.Name)
                   .HasMaxLength(100)
                   .IsRequired();

            builder.HasIndex(C => C.Name)
                   .IsUnique();

            builder.Property(C => C.Specialty)
                   .HasMaxLength(100)
                   .IsRequired();

            builder.Property(C => C.Location)
                   .HasMaxLength(200)
                   .IsRequired();

            builder.Property(C => C.Phone)
                   .HasMaxLength(20)
                   .IsRequired();
        }
    }
}
