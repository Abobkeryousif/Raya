
namespace Raya.Infrastructure.EntitesConfiguration
{
    public class MedicalRecordConfiguration : IEntityTypeConfiguration<MedicalRecord>
    {
        public void Configure(EntityTypeBuilder<MedicalRecord> builder)
        {
            builder.HasKey(i=> i.Id);

            builder.Property(n => n.Notes)
                .HasMaxLength(300);

            builder.HasOne(p => p.Patient)
                .WithMany(mr => mr.MedicalRecords)
                .HasForeignKey(p => p.PatientId).OnDelete(DeleteBehavior.Restrict); ;

            builder.HasMany(p => p.Prescriptions)
                .WithOne(mr => mr.MedicalRecord)
                 .OnDelete(DeleteBehavior.Restrict); 

        }
    }
}
