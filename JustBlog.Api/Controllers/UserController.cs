using JustBlog.Application.Services.Implementtations;
using JustBlog.Application.Services.Interface;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace JustBlog.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {
        private readonly IUserService _userService;

        public UserController(IUserService userService)
        {
            _userService = userService;
        }

        [HttpGet]
        public async Task<ActionResult> GetAllUsers()
        {
            return Ok(await _userService.GetAllUsersAsync());
        }

        [HttpGet("{id}")]
        public async Task<ActionResult> GetUser(Guid id)
        {
            return Ok(await _userService.GetUserByIdAsync(id));
        }

        [HttpGet("id")]
        public async Task<IActionResult> GetIdUser()
        {
            try
            {
                var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

                return Ok(userId);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Lỗi khi lấy userId: {ex.Message}. Bạn hãy đăng nhập lại!");
                return StatusCode(500, "Đã xảy ra lỗi khi truy xuất thông tin người dùng.");
            }
        }

        [HttpDelete("delete/{id}")]
        public async Task<IActionResult> DeleteUser(Guid id)
        {
                await _userService.DeleteUserAsync(id);
                return Ok();
        }
    }
}
