namespace Raya.Core.Models
{
    public class User
    {
        public int Id { get; set; }
        public string Username { get; set; } = null!;
        public string Email { get; set; } = null!;
        public string Phone { get; set; } = null!;
        public string? Location { get; set; } 
        public string Password { get; set; }
        public UserRole? Role { get; set; } 
    }

}
