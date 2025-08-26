using JustBlog.Application.Dtos.PostDto;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Net.Http;

namespace JustBlog.App.ViewComponents
{
    public class MostViewedPostsViewComponent : ViewComponent
    {
        private readonly HttpClient _httpClient;
        private const string ApiUrl = "https://localhost:7205/api/Post";
        public MostViewedPostsViewComponent(IHttpClientFactory httpClientFactory)
        {
            _httpClient = httpClientFactory.CreateClient();
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            var mostViewedPosts = await _httpClient.GetFromJsonAsync<List<PostDto>>($"{ApiUrl}/MostViewedPosts");

            return View("/Views/Shared/Components/MostViewedPosts/_ListPosts.cshtml", mostViewedPosts);
        }
    }
}
