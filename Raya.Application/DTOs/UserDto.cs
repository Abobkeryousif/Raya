namespace Raya.Application.DTOs
{
    public record UserDto
    {
        public string Username { get; set; } = null!;
        public string Email { get; set; } = null!;
        public string Phone { get; set; } = null!;
        public string? Location { get; set; }
        public string Password { get; set; }
    }

    public record GetUserDto
    {
        public string Username { get; set; } = null!;
        public string Email { get; set; } = null!;
        public string Phone { get; set; } = null!;
        public string? Location { get; set; }
    }

    public record UpdateUserDto : GetUserDto;

    public record LoginDto
    {
        public string email { get; set;  }
        public string password { get; set; } 
    } 
}
