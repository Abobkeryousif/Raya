namespace Raya.Infrastructure.Implemention
{
    public class UserRepository : IUserRepository
    {
        private readonly ApplicationDbContaxt _contaxt;
        public UserRepository(ApplicationDbContaxt contaxt)
        {
            _contaxt = contaxt;
        }

        public string DeleteUser(int id)
        {
            var deletedUser = _contaxt.User.Find(id);
            if (deletedUser == null)
                throw new ArgumentNullException($"not found with id: {id}");

            _contaxt.User.Remove(deletedUser);
            _contaxt.SaveChanges();

            return $"User Deleted Successfly {deletedUser.Username}";
        }

        public async Task<List<GetUserDto>> GetUsersAsync()
        {
            var user = await _contaxt.User.ToListAsync();
            if (user.Count < 0)
                throw new ArgumentException("not found any result!");

            var userDto = user.Select(u => new GetUserDto
            {
                Username = u.Username,
                Email = u.Email,
                Phone = u.Phone,
                Location = u.Location,
            }).ToList();

            return userDto;
        }

        public async Task UpdateUserAsync(int id, UpdateUserDto updateUserDto)
        {
            var updateUser = await _contaxt.User.FirstOrDefaultAsync(u=> u.Id == id);
            if (updateUser == null)
                throw new ArgumentNullException($"not found with id: {id}");
            

            updateUser.Username = updateUserDto.Username;
            updateUser.Email = updateUserDto.Email;
            updateUser.Phone = updateUserDto.Phone;
            updateUser.Location = updateUserDto.Location;

            _contaxt.User.Update(updateUser);
            await _contaxt.SaveChangesAsync();
        }

        public async Task<string> UserRegiater(UserDto userDto)
        {
            var isExistUser = IsExist(u=> u.Email == userDto.Email);
            if (isExistUser)
                return $"This User Already Added";

            var EncriptedPassword = BCrypt.Net.BCrypt.HashPassword(userDto.Password);
            var user = new User
            {
                Username = userDto.Username,
                Email = userDto.Email,
                Phone = userDto.Phone,
                Location = userDto.Location,
                Password = EncriptedPassword,
            };

            await _contaxt.AddAsync(user);
            await _contaxt.SaveChangesAsync();

            return $"Register Complete Successfly {user.Username}";
        }

        private bool IsExist(Expression<Func<User, bool>> filter = null)
        {
            return _contaxt.Set<User>().Any(filter);
        }
    }
}
