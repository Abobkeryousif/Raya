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

        [HttpDelete("{id}")]
        public IActionResult DeleteUser(int id)
        {
            _unitofwork.UserRepository.DeleteUser(id);
            return Ok($"user deleted successfly");
        }
            

    }
}
