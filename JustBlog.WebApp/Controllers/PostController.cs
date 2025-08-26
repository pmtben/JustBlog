using JustBlog.Application.Dtos.PostDto;
using JustBlog.Domain.Entites;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Net.Http.Headers;
using System.Net.Http;
using System.Text.Json;
using JustBlog.Application.Dtos.CategoryDto;
using JustBlog.Application.Dtos.CommentDto;
using JustBlog.Application.ViewModel;
using System.Security.Claims;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Extensions.Hosting;
using JustBlog.Application.Dtos.BaseDto;

namespace JustBlog.App.Controllers
{
    public class PostController : Controller
    {
        private readonly HttpClient _httpClient;
        private const string ApiUrl = "https://localhost:7205/api/Post";
        private const string ApiUrlCategory = "https://localhost:7205/api/Category";
        private const string ApiUser = "https://localhost:7205/api/user";
        private const string ApiComment = "https://localhost:7205/api/Comment";
        private const string ApiRate = "https://localhost:7205/api/rate";
        public PostController(IHttpClientFactory httpClientFactory)
        {
            _httpClient = httpClientFactory.CreateClient();
        }

        public async Task<IActionResult> Index(string viewMode = "default", string? categoryname = null, int page = 1)
        {
            int pageSize = 5; // Cố định số bài viết trên mỗi trang

            // Lấy danh sách category một lần duy nhất
            ViewBag.Categories = await _httpClient.GetFromJsonAsync<List<CategoryDto>>($"{ApiUrlCategory}");
            ViewBag.SelectedCategory = categoryname;

            // Gửi request đến API để lấy bài viết có phân trang
            string requestUrl = !string.IsNullOrEmpty(categoryname)
                ? $"{ApiUrl}/category/{categoryname}/page/{page}/{pageSize}"
                : $"{ApiUrl}/page/{page}/{pageSize}";

            var pageResult = await _httpClient.GetFromJsonAsync<PageResultDto<PostDto>>(requestUrl);

            if (pageResult == null)
            {
                return View(new List<PostDto>());
            }

            // Nếu viewMode là "latest", sắp xếp theo ngày tạo giảm dần
            if (viewMode == "latest")
            {
                pageResult.Items = pageResult.Items.OrderByDescending(p => p.CreateDate).ToList();
            }

            // Truyền dữ liệu phân trang xuống View
            ViewBag.ViewMode = viewMode;
            ViewBag.CurrentPage = page;
            ViewBag.TotalPages = (int)Math.Ceiling((double)pageResult.TotalItems / pageResult.PageSize);

            return View(pageResult.Items);
        }
       
        public async Task<IActionResult> RatePost(Guid postId, int score)
        {
            string token = Request.Cookies["AuthToken"];

            string userId = null;

            try
            {
                var tokenJson = JsonSerializer.Deserialize<Dictionary<string, string>>(token);
                string actualToken = tokenJson["token"];

                _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", actualToken);

                // Gọi API để lấy userId
                userId = await _httpClient.GetStringAsync($"{ApiUser}/id");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Lỗi khi lấy userId: {ex.Message}");
            }

            // Tạo đối tượng đánh giá
            var rateDto = new
            {
                PostId = postId,
                Score = score,
                UserId = userId
            };

            // Gửi đánh giá lên API
            var response = await _httpClient.PostAsJsonAsync($"{ApiRate}/", rateDto);

            // Thông báo kết quả
            if (response.IsSuccessStatusCode)
            {
                TempData["SuccessMessage"] = "Cảm ơn bạn đã đánh giá!";
            }
            else
            {
                TempData["ErrorMessage"] = "Bạn cần đăng nhập hoặc bạn đã đánh giá rồi!";
            }
            return RedirectToAction("Details", new { id = postId });
        }


        public async Task<IActionResult> Details(Guid id)
        {
            // Lấy thông tin bài viết
            var post = await _httpClient.GetFromJsonAsync<PostDetailDto>($"{ApiUrl}/{id}");

            // Lấy danh sách comment theo bài viết
            var comments = await _httpClient.GetFromJsonAsync<List<CommentDto>>($"{ApiComment}/{id}");

            // Tạo ViewModel chứa cả Post và Comment
            var viewModel = new PostDetailViewModel
            {
                Post = post,
                Comments = comments
            };

            return View(viewModel);
        }

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            var categories = await _httpClient.GetFromJsonAsync<List<CategoryDto>>($"{ApiUrlCategory}");

            // Chuyển đổi từ CategoryDto sang SelectListItem để dropdown hiển thị đúng
            ViewBag.Categories = categories.Select(c => new SelectListItem
            {
                Value = c.NameCategory,  // Giá trị sẽ gửi lên server
                Text = c.NameCategory    // Hiển thị trong dropdown
            }).ToList();

            string token = Request.Cookies["AuthToken"];

            string userId = null;
            var model = new PostCreateDto();
            try
            {
                var tokenJson = JsonSerializer.Deserialize<Dictionary<string, string>>(token);
                string actualToken = tokenJson["token"];

                _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", actualToken);

                // Gọi API để lấy userId
                userId = await _httpClient.GetStringAsync($"{ApiUser}/id");
                model = new PostCreateDto { UserId = Guid.Parse(userId) }; // Gán UserId vào model
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Lỗi khi lấy userId: {ex.Message}");
            }
            
            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> Create(PostCreateDto postCreateDto)
        {
            if (!ModelState.IsValid)
            {
                return View(postCreateDto);
            }

            var tags = postCreateDto.TagNames[0];
            tags = tags.Trim('[', ']');
            // Tách chuỗi dựa vào dấu phẩy (,) và loại bỏ dấu ngoặc kép
            postCreateDto.TagNames.RemoveAt(0);
            postCreateDto.TagNames = tags.Split(',')
                                 .Select(tag => tag.Trim('"')) // Loại bỏ dấu ngoặc kép
                                 .ToList();

            try
            {
                var response = await _httpClient.PostAsJsonAsync($"{ApiUrl}", postCreateDto);

                if (response.IsSuccessStatusCode)
                {
                    return RedirectToAction("Index"); // Chuyển về danh sách bài viết
                }
                else
                {
                    TempData["ErrorMessage"] = "Có lỗi xảy ra khi tạo bài viết!";
                }
            }
            catch (Exception)
            {
                TempData["ErrorMessage"] = "Lỗi kết nối đến server!";
            }

            return View(postCreateDto);
        }

        public async Task<IActionResult> Update(Guid id)
        {
            var post = await _httpClient.GetFromJsonAsync<PostDetailDto>($"{ApiUrl}/{id}");
            if (post == null)
            {
                return NotFound();
            }

            // Combine tags into a single string
            var tagString = string.Join(", ", post.Tags.Select(t => t.NameTag));

            post.TagName = tagString;

            var categories = await _httpClient.GetFromJsonAsync<List<CategoryDto>>($"{ApiUrlCategory}");
            // Chuyển đổi từ CategoryDto sang SelectListItem để dropdown hiển thị đúng
            ViewBag.Categories = categories.Select(c => new SelectListItem
            {
                Value = c.NameCategory,  // Giá trị sẽ gửi lên server
                Text = c.NameCategory    // Hiển thị trong dropdown
            }).ToList();

            return View(post);
        }

        [HttpPost]
        public async Task<IActionResult> Update(Guid id, PostDetailDto postDetailDto)
        {
            
            //var tags = postUpdateDto.Tags[0];
            //tags = tags.Trim('[', ']');
            // Tách chuỗi dựa vào dấu phẩy (,) và loại bỏ dấu ngoặc kép
            PostCreateDto postCreteDto = new PostCreateDto();

            postCreteDto.TagNames = postDetailDto.TagName.Split(',')
                                 .Select(tag => tag.Trim('"')) // Loại bỏ dấu ngoặc kép
                                 .ToList();
            postCreteDto.Title = postDetailDto.Title;
            postCreteDto.PostContent = postDetailDto.PostContent;
            postCreteDto.CategoryName = postDetailDto.CategoryName;
            try
            {
                var response = await _httpClient.PutAsJsonAsync($"{ApiUrl}/{id}", postCreteDto);
                if (response.IsSuccessStatusCode)
                {
                    return RedirectToAction("GetPostByUserId");
                }
                else
                {
                    TempData["ErrorMessage"] = "Có lỗi xảy ra khi cập nhật bài viết!";
                }
            }
            catch (Exception)
            {
                TempData["ErrorMessage"] = "Lỗi kết nối đến server!";
            }
            return View("GetPostByUserId");
        }

        [HttpDelete]
        public async Task<IActionResult> Delete(Guid id)
        {
            var response = await _httpClient.DeleteAsync($"{ApiUrl}/{id}");
            if (response.IsSuccessStatusCode)
            {
                return RedirectToAction("GetPostByUserId");
            }
            else
            {
                TempData["ErrorMessage"] = "Có lỗi xảy ra khi xóa bài viết!";
            }
            return RedirectToAction("GetPostByUserId");
        }

        [HttpPost]
        public async Task<IActionResult> AddComment(CommentCreateDto commentDto)
        {

            commentDto.CreateDate = DateTime.UtcNow; // Gán thời gian hiện tại

            string token = Request.Cookies["AuthToken"];

            try
            {
                var tokenJson = JsonSerializer.Deserialize<Dictionary<string, string>>(token);
                string actualToken = tokenJson["token"];

                _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", actualToken);

                // Gọi API để lấy userId
                string userIdString = await _httpClient.GetStringAsync($"{ApiUser}/id");
                commentDto.UserId = Guid.Parse(userIdString);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Lỗi khi lấy userId: {ex.Message}");
            }

            var response = await _httpClient.PostAsJsonAsync($"{ApiComment}", commentDto);

            if (response.IsSuccessStatusCode)
            {
                TempData["CommentSuccessMessage"] = "Bình luận đã được gửi!";
            }
            else
            {
                TempData["CommentErrorMessage"] = "Có lỗi xảy ra khi gửi bình luận!";
            }

            return RedirectToAction("Details", new { id = commentDto.PostId });
        }


        public async Task<IActionResult> GetPostByUserId(Guid id)
        {
            string token = Request.Cookies["AuthToken"];

            var posts = new List<PostUpdateDto>();
            try
            {
                var tokenJson = JsonSerializer.Deserialize<Dictionary<string, string>>(token);
                string actualToken = tokenJson["token"];

                _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", actualToken);

                // Gọi API để lấy userId
                string userIdString = await _httpClient.GetStringAsync($"{ApiUser}/id");
                id = Guid.Parse(userIdString);

                posts = await _httpClient.GetFromJsonAsync<List<PostUpdateDto>>($"{ApiUrl}/user/{id}");
                
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Lỗi khi lấy userId: {ex.Message}");
            }
            return View(posts);
        }
    }
}