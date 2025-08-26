using JustBlog.Application.Dtos.TagDto;
using JustBlog.Infrastructure.Repository.Interfaces;
using Microsoft.AspNetCore.Mvc;
using System.Net.Http;

namespace JustBlog.App.ViewComponents
{
    public class MostTagsViewComponent : ViewComponent
    {
        private readonly HttpClient httpClient;
        private const string ApiUrl = "https://localhost:7205/api/Tag";
        public MostTagsViewComponent(IHttpClientFactory httpClientFactory)
        {
            httpClient = httpClientFactory.CreateClient();
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            var tags = await httpClient.GetFromJsonAsync<List<TagMostDto>>($"{ApiUrl}/mostTag");
            return View("_PartialMostTag", tags);
        }
    }
}
