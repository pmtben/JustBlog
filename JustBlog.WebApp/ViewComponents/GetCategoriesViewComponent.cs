using JustBlog.Application.Dtos.CategoryDto;
using Microsoft.AspNetCore.Mvc;

namespace JustBlog.App.ViewComponents
{
    public class GetCategoriesViewComponent : ViewComponent
    {
        private readonly HttpClient _httpClient;
        private const string ApiUrl = "https://localhost:7205/api/Category";
        public GetCategoriesViewComponent(IHttpClientFactory httpClientFactory)
        {
            _httpClient = httpClientFactory.CreateClient();
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            var categories = await _httpClient.GetFromJsonAsync<List<CategoryDto>>($"{ApiUrl}");

            return View("_ListCategories", categories);
        }
    }
}
