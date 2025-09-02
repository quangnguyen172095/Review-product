using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Newtonsoft.Json;
using System.Net.Http.Headers;
using WebApp.Models;

namespace WebApp.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly IConfiguration _config;

        public AdminController(IHttpClientFactory httpClientFactory, IConfiguration config)
        {
            _httpClientFactory = httpClientFactory;
            _config = config;
        }

        public async Task<IActionResult> Index(string show = "products")
        {
            var model = new AdminDashboardViewModel
            {
                Show = show,
                Products = new List<ProductViewModel>(),
                Reports = new List<ReportViewModel>(),
                Users = new List<UserViewModel>()
            };

            var client = _httpClientFactory.CreateClient();
            string jwtToken = User.Claims.FirstOrDefault(c => c.Type == "jwt")?.Value;

            Console.WriteLine("🛡️ JWT token: " + jwtToken); // ✅ In ra để chắc chắn có token

            if (string.IsNullOrEmpty(jwtToken))
            {
                return RedirectToAction("Login", "Account");
            }

            client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", jwtToken);

            string apiBase = _config["ApiBaseUrl"] + "/api/AdminDashboard";

            if (show == "products")
            {
                var res = await client.GetAsync($"{apiBase}/products");
                Console.WriteLine("📦 API status: " + res.StatusCode);

                if (res.IsSuccessStatusCode)
                {
                    var json = await res.Content.ReadAsStringAsync();
                    Console.WriteLine("✅ Product JSON: " + json); // 👈 In JSON để kiểm tra nội dung
                    model.Products = JsonConvert.DeserializeObject<List<ProductViewModel>>(json);
                }
                else
                {
                    var error = await res.Content.ReadAsStringAsync();
                    Console.WriteLine("❌ Product API error: " + error); // 👈 Nếu lỗi, in ra chi tiết
                }

            }
            else if (show == "reports")
            {
                var res = await client.GetAsync($"{apiBase}/reports");
                if (res.IsSuccessStatusCode)
                {
                    var json = await res.Content.ReadAsStringAsync();
                    model.Reports = JsonConvert.DeserializeObject<List<ReportViewModel>>(json);
                }
            }
            else if (show == "users")
            {
                var res = await client.GetAsync($"{apiBase}/users");
                if (res.IsSuccessStatusCode)
                {
                    var json = await res.Content.ReadAsStringAsync();
                    model.Users = JsonConvert.DeserializeObject<List<UserViewModel>>(json);
                }
            }

            return View(model);
        }

        [HttpGet]
        public async Task<IActionResult> EditProduct(int productId)
        {
            var token = HttpContext.User.FindFirst("jwt")?.Value;
            var client = _httpClientFactory.CreateClient();
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

            var response = await client.GetAsync($"{_config["ApiBaseUrl"]}/api/AdminDashboard/products"); // hoặc endpoint lấy 1 sản phẩm
            var products = JsonConvert.DeserializeObject<List<AdminProductViewModel>>(await response.Content.ReadAsStringAsync());
            var product = products.FirstOrDefault(p => p.ProductId == productId);
            if (product == null) return NotFound();

            ViewBag.Categories = new SelectList(await GetCategoriesAsync(token), "CategoryId", "CategoryName", product.CategoryId);
            return View(product);
        }

        [HttpPost]
        public async Task<IActionResult> EditProduct(AdminProductViewModel model)
        {
            ModelState.Remove("MainImage");
            ModelState.Remove("DetailImage1");
            ModelState.Remove("DetailImage2");
            ModelState.Remove("DetailImage3");
            var token = HttpContext.User.FindFirst("jwt")?.Value;

            if (!ModelState.IsValid)
            {
                
                ViewBag.Categories = new SelectList(await GetCategoriesAsync(token), "CategoryId", "CategoryName", model.CategoryId);
                return View(model);
            }

            
            var client = _httpClientFactory.CreateClient();
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

            var form = new MultipartFormDataContent();
            form.Add(new StringContent(model.ProductName), "ProductName");
            form.Add(new StringContent(model.ProductDescription), "ProductDescription");
            form.Add(new StringContent(model.Price.ToString()), "Price");
            form.Add(new StringContent(model.CategoryId.ToString()), "CategoryId");
            form.Add(new StringContent(model.Text1 ?? ""), "Text1");
            form.Add(new StringContent(model.Text2 ?? ""), "Text2");
            form.Add(new StringContent(model.Text3 ?? ""), "Text3");

            if (model.MainImage != null) form.Add(new StreamContent(model.MainImage.OpenReadStream()), "MainImage", model.MainImage.FileName);
            if (model.DetailImage1 != null) form.Add(new StreamContent(model.DetailImage1.OpenReadStream()), "DetailImage1", model.DetailImage1.FileName);
            if (model.DetailImage2 != null) form.Add(new StreamContent(model.DetailImage2.OpenReadStream()), "DetailImage2", model.DetailImage2.FileName);
            if (model.DetailImage3 != null) form.Add(new StreamContent(model.DetailImage3.OpenReadStream()), "DetailImage3", model.DetailImage3.FileName);

            var response = await client.PutAsync($"{_config["ApiBaseUrl"]}/api/AdminProduct/{model.ProductId}", form);
            if (response.IsSuccessStatusCode)
                return RedirectToAction("Index", new { show = "products" });

            ModelState.AddModelError("", "Update failed.");
            ViewBag.Categories = new SelectList(await GetCategoriesAsync(token), "CategoryId", "CategoryName", model.CategoryId);
            return View(model);
        }


        private async Task<List<Category>> GetCategoriesAsync(string token)
        {
            var client = _httpClientFactory.CreateClient();
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

            // Sửa chỗ này: Gọi đúng API bạn vừa thêm
            var response = await client.GetAsync($"{_config["ApiBaseUrl"]}/api/AdminProduct/categories");

            if (!response.IsSuccessStatusCode)
                return new List<Category>();

            var json = await response.Content.ReadAsStringAsync();
            return JsonConvert.DeserializeObject<List<Category>>(json);
        }

        [HttpGet]
        public async Task<IActionResult> CreateProduct()
        {
            var token = HttpContext.User.FindFirst("jwt")?.Value;
            var categories = await GetCategoriesAsync(token);
            ViewBag.Categories = new SelectList(categories, "CategoryId", "CategoryName");

            return View();
        }

        [HttpPost]
        public async Task<IActionResult> CreateProduct(AdminProductViewModel model, IFormFile MainImage, IFormFile DetailImage1, IFormFile DetailImage2, IFormFile DetailImage3)
        {
            var token = HttpContext.User.FindFirst("jwt")?.Value;
            var client = _httpClientFactory.CreateClient();
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

            var form = new MultipartFormDataContent
    {
        { new StringContent(model.ProductName), "ProductName" },
        { new StringContent(model.ProductDescription), "ProductDescription" },
        { new StringContent(model.Price.ToString()), "Price" },
        { new StringContent(model.CategoryId.ToString()), "CategoryId" },
        { new StringContent(model.Text1 ?? ""), "Text1" },
        { new StringContent(model.Text2 ?? ""), "Text2" },
        { new StringContent(model.Text3 ?? ""), "Text3" }
    };

            if (MainImage != null) form.Add(new StreamContent(MainImage.OpenReadStream()), "MainImage", MainImage.FileName);
            if (DetailImage1 != null) form.Add(new StreamContent(DetailImage1.OpenReadStream()), "DetailImage1", DetailImage1.FileName);
            if (DetailImage2 != null) form.Add(new StreamContent(DetailImage2.OpenReadStream()), "DetailImage2", DetailImage2.FileName);
            if (DetailImage3 != null) form.Add(new StreamContent(DetailImage3.OpenReadStream()), "DetailImage3", DetailImage3.FileName);

            var response = await client.PostAsync($"{_config["ApiBaseUrl"]}/api/AdminProduct", form);

            if (response.IsSuccessStatusCode)
            {
                return RedirectToAction("Index", new { show = "products" });
            }

            // 📛 In chi tiết lỗi từ API
            var error = await response.Content.ReadAsStringAsync();
            Console.WriteLine("❌ API Create Error: " + error);
            ModelState.AddModelError("", $"Create failed: {error}");

            // Load lại danh sách category để dropdown không bị lỗi
            ViewBag.Categories = new SelectList(await GetCategoriesAsync(token), "CategoryId", "CategoryName", model.CategoryId);
            return View(model);

        }

        [HttpPost]
        public async Task<IActionResult> DeleteProduct(int productId)
        {
            var token = HttpContext.User.FindFirst("jwt")?.Value;
            var client = _httpClientFactory.CreateClient();
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

            var response = await client.DeleteAsync($"{_config["ApiBaseUrl"]}/api/AdminDashboard/products/{productId}");

            if (response.IsSuccessStatusCode)
            {
                return RedirectToAction("Index", new { show = "products" });
            }

            TempData["Error"] = "Failed to delete product.";
            return RedirectToAction("Index", new { show = "products" });
        }

        [HttpPost]
        public async Task<IActionResult> DeleteReport(int reportId)
        {
            var token = HttpContext.User.FindFirst("jwt")?.Value;
            var client = _httpClientFactory.CreateClient();
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

            var response = await client.DeleteAsync($"{_config["ApiBaseUrl"]}/api/AdminDashboard/reports/{reportId}");

            if (response.IsSuccessStatusCode)
            {
                return RedirectToAction("Index", new { show = "reports" });
            }

            TempData["Error"] = "Failed to delete report.";
            return RedirectToAction("Index", new { show = "reports" });
        }




    }
}
