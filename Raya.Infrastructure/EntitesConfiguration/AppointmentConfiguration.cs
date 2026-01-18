namespace Raya.Infrastructure.EntitesConfiguration
{
    public class AppointmentConfiguration : IEntityTypeConfiguration<Appointment>
    {
        public void Configure(EntityTypeBuilder<Appointment> builder)
        {
            builder.HasKey(i=> i.Id);

            builder.HasOne(p => p.Patient)
                .WithMany(a=> a.Appointments)
                .HasForeignKey(i => i.PatientId);

            builder.HasOne(d => d.Doctor)
                .WithMany(a => a.Appointments)
                .HasForeignKey(i => i.DoctorId);
        }
    }
}
