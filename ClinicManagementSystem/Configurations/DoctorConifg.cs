using ClinicManagementSystem.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ClinicManagementSystem.Configurations
{
    public class DoctorConifg : IEntityTypeConfiguration<Doctor>
    {
        public void Configure(EntityTypeBuilder<Doctor> builder)
        {
            builder.Property(D => D.FullName)
                   .HasMaxLength(100)
                   .IsRequired();

            builder.Property(D => D.Email)
                   .HasMaxLength(100)
                   .IsRequired();

            builder.HasIndex(D => D.Email)
                   .IsUnique();

            builder.Property(D => D.Phone)
                   .HasMaxLength(20)
                   .IsRequired();

            builder.HasIndex(D => D.Phone)
                   .IsUnique();

            builder.Property(D => D.Title)
                   .HasConversion<string>()
                   .HasMaxLength(20);

            builder.HasOne(D => D.Clinic)
                   .WithMany(C => C.Doctors)
                   .HasForeignKey(D => D.ClinicId)
                   .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
