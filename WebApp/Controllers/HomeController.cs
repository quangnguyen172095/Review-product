using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.Diagnostics;
using WebApp.Models;


namespace WebApp.Controllers
{
    public class HomeController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly string _apiBaseUrl = "https://localhost:5001/api/products";

        public HomeController(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        public async Task<IActionResult> Index(int? categoryId, string priceRange)
        {
            var client = _httpClientFactory.CreateClient();

            string url;

            // 👇 Ưu tiên gọi API chính xác theo logic filter
            if (categoryId.HasValue && string.IsNullOrEmpty(priceRange))
            {
                url = $"http://localhost:5001/api/Products/by-category/{categoryId.Value}";
            }
            else if (!string.IsNullOrEmpty(priceRange) && !categoryId.HasValue)
            {
                url = $"http://localhost:5001/api/Products?priceRange={priceRange}";
            }
            else if (categoryId.HasValue && !string.IsNullOrEmpty(priceRange))
            {
                url = $"http://localhost:5001/api/Products?categoryId={categoryId.Value}&priceRange={priceRange}";
            }
            else
            {
                url = "http://localhost:5001/api/Products/odata?$orderby=UploadDate desc";
            }

            Console.WriteLine("🔗 API URL được gọi: " + url);

            var productResponse = await client.GetAsync(url);
            var categoryResponse = await client.GetAsync("http://localhost:5001/api/Products/categories");

            var products = new List<ProductViewModel>();
            var categories = new List<Category>();

            if (productResponse.IsSuccessStatusCode)
            {
                var json = await productResponse.Content.ReadAsStringAsync();
                products = JsonConvert.DeserializeObject<List<ProductViewModel>>(json);
            }

            if (categoryResponse.IsSuccessStatusCode)
            {
                var catJson = await categoryResponse.Content.ReadAsStringAsync();
                categories = JsonConvert.DeserializeObject<List<Category>>(catJson);
            }

            return View(new HomePageViewModel
            {
                Products = products,
                Categories = categories,
                SelectedCategoryId = categoryId,
                SelectedPriceRange = priceRange
            });
        }





    }
}
