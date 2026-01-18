using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Raya.Infrastructure.EntitesConfiguration
{
    public class PatientConfiguration : IEntityTypeConfiguration<Patient>
    {
        public void Configure(EntityTypeBuilder<Patient> builder)
        {
            builder.HasKey(i => i.Id);

            builder.Property(fn=> fn.fullName)
                .IsRequired()
                .HasMaxLength(50);

            builder.Property(p=> p.phoneNumber)
                .HasMaxLength(14);

            builder.Property(e=> e.Email)
                .IsRequired()
                .HasMaxLength(20);                
               
        }
    }
}
