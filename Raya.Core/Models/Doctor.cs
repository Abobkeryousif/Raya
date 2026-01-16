namespace Raya.Core.Models
{
    public class Doctor
    {
        public int Id { get; set; }
        public string fullName { get; set; }
        public string Spacialty  { get; set; }
        public string phoneNumber { get; set; }
        public TimeSpan WorkStartTime { get; set; }
        public TimeSpan WorkEndTime { get; set; }
        public int maxPatientPerDay { get; set; } = 12;

        // Navigation Property
        public ICollection<Appointment> Appointments { get; set; } = new List<Appointment>();

    }
}
