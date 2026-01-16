namespace Raya.Core.Models
{
    public class Patient
    {
        public int Id { get; set; }
        public string fullName { get; set; }
        public DateTime dateOfBirth { get; set; }
        public Gender Gender { get; set; }
        public string? phoneNumber { get; set; }
        public string Email { get; set; }

        //Navigation Properties
        public ICollection<Appointment> Appointments { get; set; } = new List<Appointment>();
        public ICollection<MedicalRecord> MedicalRecords { get; set; } = new List<MedicalRecord>();
    }
}
