using JustBlog.Application.Dtos.CategoryDto;
using Microsoft.AspNetCore.Mvc;

namespace JustBlog.App.Controllers
{
    public class CategoryController : Controller
    {
        private readonly HttpClient httpClient;
        private const string ApiUrl = "https://localhost:7205/api/category";
        public CategoryController(IHttpClientFactory httpClientFactory)
        {
            httpClient = httpClientFactory.CreateClient();
        }
        public IActionResult Index()
        {
            return View();
        }


        [HttpGet]
        public async Task<IActionResult> CreateCategory()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> CreateCategory(CategoryCreateDto categoryCreateDto)
        {
            var response = await httpClient.PostAsJsonAsync(ApiUrl, categoryCreateDto);
            if (response.IsSuccessStatusCode)
            {
                return RedirectToAction("CategoryIndex", "Admin");
            }

            //else if (response.StatusCode == System.Net.HttpStatusCode.Forbidden) // 403 - Không có quyền
            //{
            //    TempData["ErrorMessage"] = "Bạn không có quyền thực hiện thao tác này.";
            //    return RedirectToAction("CategoryIndex", "Admin");
            //}

            //else if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized) // 401 - Chưa đăng nhập
            //{
            //    TempData["ErrorMessage"] = "Vui lòng đăng nhập để tiếp tục.";
            //    return RedirectToAction("Login", "Account");
            //}
            return BadRequest();
        }
    }
}
