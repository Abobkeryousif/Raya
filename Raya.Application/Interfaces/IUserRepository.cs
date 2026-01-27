namespace Raya.Application.Interfaces
{
    public interface IUserRepository
    {
        Task<string> UserRegiater(UserDto userDto);
        Task<List<GetUserDto>> GetUsersAsync();
        Task UpdateUserAsync(int id , UpdateUserDto updateUserDto);
        void ApplyRoleForUser(int userId, string userRole);
        Task<string> UserLoginAsync(LoginDto loginDto);
        Task DeleteUser(int id);
    }
}
