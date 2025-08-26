using JustBlog.Application.Dtos.LoginDto;
using JustBlog.Application.Dtos.UserDto;
using Microsoft.AspNetCore.Mvc;

namespace JustBlog.App.Controllers
{
    public class AuthController : Controller
    {
        private readonly HttpClient _httpClient;
        private const string ApiUrlAuth = "https://localhost:7205/api/Auth";

        public AuthController(IHttpClientFactory httpClientFactory)
        {
            _httpClient = httpClientFactory.CreateClient();
        }
        public IActionResult Index()
        {
            return View();
        }


        [HttpPost]
        public async Task<IActionResult> Index(LoginDto loginDto)
        {
            var response = await _httpClient.PostAsJsonAsync($"{ApiUrlAuth}/login", loginDto);

            if (response.IsSuccessStatusCode)
            {
                var token = await response.Content.ReadAsStringAsync(); // Đọc dữ liệu JSON từ API
                                                                        // Lấy token từ phản hồi

                if (!string.IsNullOrEmpty(token))
                {
                    Response.Cookies.Append("AuthToken", token);
                    return RedirectToAction("Index", "Post"); // Điều hướng sau khi đăng nhập thành công
                }
            }

            // Nếu đăng nhập thất bại, hiển thị thông báo lỗi
            ViewBag.Error = "Đăng nhập thất bại. Vui lòng kiểm tra lại tài khoản hoặc mật khẩu.";
            return View();
        }

        [HttpGet("register")]

        public async Task<IActionResult> Register()
        {
            return View();
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register(UserCreateDto registerDto)
        {
            var response = await _httpClient.PostAsJsonAsync($"{ApiUrlAuth}/register", registerDto);

            if (response.IsSuccessStatusCode)
            {
                TempData["SuccessMessage"] = "Registration successful! You can now log in.";
            }
            else
            {
                TempData["ErrorMessage"] = "Registration failed. Please try again.";
            }
           
            return View();
        }

        public async Task<IActionResult> Logout()
        {
            Response.Cookies.Delete("AuthToken");

            return RedirectToAction("Index", "Post");
        }
    }
}
