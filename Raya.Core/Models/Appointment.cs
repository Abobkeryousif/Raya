namespace Raya.Core.Models
{
    public class Appointment
    {
        public int Id { get; set; }
        public int DoctorId { get; set; }
        public int PatientId { get; set; }
        public DateTime AppointmentDate { get; set; }
        public TimeSpan StartTime { get; set; }
        public TimeSpan EndTime { get; set; }
        public AppointmentStatus AppointmentStatus { get; set; }

        // Navigation Properties
        public Patient Patient { get; set; } 
        public Doctor Doctor { get; set; } 
        public MedicalRecord? MedicalRecord { get; set; }
    }
}
