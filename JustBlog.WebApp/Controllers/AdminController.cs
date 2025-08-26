using JustBlog.Application.Dtos.CategoryDto;
using JustBlog.Application.Dtos.CommentDto;
using JustBlog.Application.Dtos.PostDto;
using JustBlog.Application.Dtos.RoleDto;
using JustBlog.Application.Dtos.TagDto;
using JustBlog.Application.Dtos.UserDto;
using Microsoft.AspNetCore.Mvc;
using System.Net.Http.Headers;
using System.Text.Json;

namespace JustBlog.App.Controllers
{
    public class AdminController : Controller
    {
        private readonly HttpClient _httpClient;
        private const string UserApiUrl = "https://localhost:7205/api/user";
        private const string CategoryApiUrl = "https://localhost:7205/api/category";
        private const string PostApiUrl = "https://localhost:7205/api/post";
        private const string RoleApiUrl = "https://localhost:7205/api/role";
        private const string TagApiUrl = "https://localhost:7205/api/tag";
        private const string CommentApiUrl = "https://localhost:7205/api/comment";

        public AdminController(IHttpClientFactory httpClientFactory)
        {
            _httpClient = httpClientFactory.CreateClient();
        }

        public IActionResult Index()
        {
            return View();
        }

        public async Task<IActionResult> PostIndex()
        {
            var posts = await _httpClient.GetFromJsonAsync<IEnumerable<PostDto>>(PostApiUrl);
            return View(posts);
        }

        public async Task<IActionResult> CategoryIndex()
        {
            var categories = await _httpClient.GetFromJsonAsync<IEnumerable<CategoryDto>>(CategoryApiUrl);
            return View(categories);
        }

        public async Task<IActionResult> UserIndex()
        {
            var users = await _httpClient.GetFromJsonAsync<IEnumerable<UserDto>>(UserApiUrl);
            return View(users);
        }

        public async Task<IActionResult> TagIndex()
        {
            var tags = await _httpClient.GetFromJsonAsync<IEnumerable<TagDto>>(TagApiUrl);
            return View(tags);
        }

        public async Task<IActionResult> CommentIndex()
        {
            var comments = await _httpClient.GetFromJsonAsync<IEnumerable<CommentDto>>(CommentApiUrl);
            return View(comments);
        }

        public async Task<IActionResult> RoleIndex()
        {
            var roles = await _httpClient.GetFromJsonAsync<IEnumerable<RoleDto>>(RoleApiUrl);
            return View(roles);
        }
    }
}
