namespace Raya.Core.Models
{
    public class MedicalRecord
    {
        public int Id { get; set; }
        public int PatientId { get; set; }
        public int AppointmentId { get; set; }

        public string? Diagnosis { get; set; }
        public string? Notes { get; set; }
        
        // Navigation Properties 
        public Patient Patient { get; set; } 
        public Appointment Appointment { get; set; } 
        public ICollection<Prescription> Prescriptions { get; set; } = new List<Prescription>();

    }
}
