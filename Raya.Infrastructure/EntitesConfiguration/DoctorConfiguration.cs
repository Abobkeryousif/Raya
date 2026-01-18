using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Raya.Infrastructure.EntitesConfiguration
{
    public class DoctorConfiguration : IEntityTypeConfiguration<Doctor>
    {
        public void Configure(EntityTypeBuilder<Doctor> builder)
        {
            builder.HasKey(i => i.Id);

            builder.Property(fn=> fn.fullName)
                .IsRequired()
                .HasMaxLength(50);

            builder.Property(p=> p.phoneNumber)
                .IsRequired()
                .HasMaxLength(14);

            builder.Property(s => s.Specialty)
                .IsRequired()
                .HasMaxLength(30);
        }
    }
}
