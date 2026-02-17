namespace Raya.Infrastructure.Implemention
{
    public class UserRepository : IUserRepository
    {
        private readonly ApplicationDbContaxt _contaxt;
        private readonly ITokenServices _tokenServices;
        public UserRepository(ApplicationDbContaxt contaxt, ITokenServices tokenServices)
        {
            _contaxt = contaxt;
            _tokenServices = tokenServices;
        }

        public void ApplyRoleForUser(int userId, string userRole)
        {
            //roles opration
            var userUpdatedRoles = _contaxt.User.FirstOrDefault(i => i.Id == userId);
            if (userUpdatedRoles == null)
                throw new NullReferenceException($"not found with id: {userId}");

            var allowedUserRole = new []{"ADMIN", "MANGER", "RECEPTION" };
              if (!allowedUserRole.Contains(userRole.ToUpper()))
                {
                     throw new ArgumentException("Invalid Role! This Only Valid Roles: Admin , Manger , Reception");
                }
            
            userUpdatedRoles.Role = userRole.ToUpper();
            _contaxt.User.Update(userUpdatedRoles);
            _contaxt.SaveChanges();
        }

        public async Task DeleteUser(int id)
        {
            var deletedUser = await _contaxt.User.FirstOrDefaultAsync(i=> i.Id == id);
            if (deletedUser == null)
                throw new ArgumentNullException($"not found with id: {id}");

            _contaxt.User.Remove(deletedUser);
            await _contaxt.SaveChangesAsync();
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

        public async Task<string> UserLoginAsync(LoginDto loginDto)
        {
            var loginUser = await _contaxt.User.FirstOrDefaultAsync(e=> e.Email == loginDto.email);
            if (loginUser == null)
                throw new ArgumentException ($"Invalid Email Or Password");

            var verifiyPassword = BCrypt.Net.BCrypt.Verify(loginDto.password,loginUser.Password);
            if(! verifiyPassword)
                throw new ArgumentException($"Invalid Email Or Password");

            var jwtToken = _tokenServices.GenerateToken(loginUser);
            _tokenServices.WriteTokenAtHttpOnlyCookie("ACCESS_TOKEN",jwtToken,DateTime.UtcNow.AddMinutes(15));

            return $"Welcome Back: {loginUser.Username}";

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
                Role = "RECEPTION"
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
