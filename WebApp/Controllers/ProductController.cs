using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.Net.Http.Headers;
using System.Text;
using WebApp.Models;
using System.Net.Http;

namespace WebApp.Controllers
{
    public class ProductController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly string _apiBaseUrl = "http://localhost:5001/api/ProductDetail";

        public ProductController(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        // GET: /Product/Detail/5
        public async Task<IActionResult> Detail(int id)
        {
            var client = _httpClientFactory.CreateClient();

            // 1. Lấy thông tin sản phẩm
            var productResponse = await client.GetAsync($"{_apiBaseUrl}/{id}");
            if (!productResponse.IsSuccessStatusCode)
            {
                return NotFound();
            }

            var productJson = await productResponse.Content.ReadAsStringAsync();
            var product = JsonConvert.DeserializeObject<ProductDetailViewModel>(productJson);

            // 2. Lấy bình luận
            var commentResponse = await client.GetAsync($"{_apiBaseUrl}/{id}/comments");
            if (commentResponse.IsSuccessStatusCode)
            {
                var commentJson = await commentResponse.Content.ReadAsStringAsync();
                var comments = JsonConvert.DeserializeObject<List<CommentViewModel>>(commentJson);
                product.Comments = comments;
            }

            return View(product);
        }

        // POST: /Product/SubmitComment
        [HttpPost]
        public async Task<IActionResult> SubmitComment(int productId, int rating, string comment)
        {
            var client = _httpClientFactory.CreateClient();

            string userName = User.Identity.IsAuthenticated ? User.Identity.Name : "Anonymous";

            var commentRequest = new
            {
                ProductId = productId,
                Rating = rating,
                Comment = comment,
                UserName = userName
            };

            var json = JsonConvert.SerializeObject(commentRequest);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            Console.WriteLine("Sending JSON: " + json);

            var response = await client.PostAsync("http://localhost:5001/api/ProductDetail/comment", content);

            if (response.IsSuccessStatusCode)
            {
                return RedirectToAction("Detail", new { id = productId });
            }
            else
            {
                var error = await response.Content.ReadAsStringAsync(); // ✅ Debug API error
                Console.WriteLine("Error from API: " + error);

                TempData["ReportMessage"] = "Failed to submit comment.";
                return RedirectToAction("Detail", new { id = productId });
            }
        }





        // POST: /Product/ReportComment
        [HttpPost]
        public async Task<IActionResult> ReportComment(int ratingId, int productId)
        {
            if (!User.Identity.IsAuthenticated)
            {
                return RedirectToAction("Login", "Auth");
            }

            var client = _httpClientFactory.CreateClient();

            var request = new
            {
                RatingId = ratingId,
                UserName = User.Identity.Name
            };

            var content = new StringContent(JsonConvert.SerializeObject(request));
            content.Headers.ContentType = new MediaTypeHeaderValue("application/json");

            var response = await client.PostAsync($"{_apiBaseUrl}/report", content);

            if (!response.IsSuccessStatusCode)
            {
                TempData[$"ReportMessage_{ratingId}"] = "You have already reported this comment.";
            }
            else
            {
                TempData[$"ReportMessage_{ratingId}"] = "Report submitted successfully.";
            }

            return RedirectToAction("Detail", new { id = productId });
        }

    }
}
