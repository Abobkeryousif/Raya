namespace Raya.Core.Models
{
    public class User
    {
        public int Id { get; set; }
        public string Username { get; set; } = null!;
        public string Email { get; set; } = null!;
        public string Password { get; set; } = null!;

        public UserRole Role { get; set; } 
        public int? DoctorId { get; set; }
    }

}
