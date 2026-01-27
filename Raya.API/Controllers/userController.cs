using System.Threading.Tasks;

namespace Raya.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class userController : ControllerBase
    {
        private readonly IUnitofwork _unitofwork;

        public userController(IUnitofwork unitofwork)
        {
            _unitofwork = unitofwork;
        }

        [HttpPost]
        public async Task<IActionResult> RegisterAsync(UserDto userDto)
        {
            return Ok(await _unitofwork.UserRepository.UserRegiater(userDto));
        }

        [HttpGet]
        public async Task<IActionResult> GetAllUsersAsync() =>
            Ok(await _unitofwork.UserRepository.GetUsersAsync());

        [HttpPut("{id:int}")]
        public async Task<IActionResult> UpdateUserAsync(int id, UpdateUserDto userDto)
        {
            await _unitofwork.UserRepository.UpdateUserAsync(id,userDto);
            return Ok("Data updated successfley!");
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> DeleteUser(int id)
        {
           await _unitofwork.UserRepository.DeleteUser(id);
            return Ok($"user deleted successfly");
        }

        [HttpPatch("{userId:int}")]
        public IActionResult PatchUserRole(int userId, string userRole)
        {
            _unitofwork.UserRepository.ApplyRoleForUser(userId, userRole);
            return Ok("Role Applied Successfy!");
        }

        [HttpPost("login")]
        public async Task<IActionResult> LoginAsync(LoginDto loginDto)
        {
            var loginUser = await _unitofwork.UserRepository.UserLoginAsync(loginDto);
            return Ok($"Welcome back!");
        }


    }
}
