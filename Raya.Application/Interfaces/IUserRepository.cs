using Raya.Core.Models;

namespace Raya.Application.Interfaces
{
    public interface IUserRepository
    {
        Task<string> UserRegiater(UserDto userDto);
        Task<List<GetUserDto>> GetUsersAsync();
        Task UpdateUserAsync(int id , UpdateUserDto updateUserDto);
        string DeleteUser(int id);
    }
}
