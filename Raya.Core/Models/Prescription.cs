namespace Raya.Core.Models
{
    public class Prescription
    {
        public int Id { get; set; }
        public int MedicalRecordId { get; set; }
        public string MedicationName { get; set; } = null!;
        public string Dosage { get; set; } = null!;
        public string Duration { get; set; } = null!;

        // Navigation
        public MedicalRecord MedicalRecord { get; set; }

    }
}
