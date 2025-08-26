using JustBlog.Application.Dtos.TagDto;
using Microsoft.AspNetCore.Mvc;

namespace JustBlog.App.Controllers
{
    public class TagController : Controller
    {
        private readonly HttpClient httpClient;
        private const string ApiUrl = "https://localhost:7205/api/Post";
        public TagController(IHttpClientFactory httpClientFactory)
        {
            httpClient = httpClientFactory.CreateClient();
        }
        public IActionResult Index()
        {
            return View();
        }

        public async Task<IActionResult> GetMostTags()
        {
            var tags = await httpClient.GetFromJsonAsync<List<TagMostDto>>($"{ApiUrl}/mostTag");
            return View(tags);
        }
    }
}
