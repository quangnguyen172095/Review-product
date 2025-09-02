using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.Security.Claims;
using System.Text;
using WebApp.Models;
using System.IdentityModel.Tokens.Jwt;

namespace WebApp.Controllers
{
    public class AccountController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly IConfiguration _config;
        private readonly string _loginApiUrl = "http://localhost:5001/api/Login";

        public AccountController(IHttpClientFactory httpClientFactory, IConfiguration config)
        {
            _httpClientFactory = httpClientFactory;
            _config = config;
        }


        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Login(string email, string password)
        {
            var loginRequest = new { Email = email, Password = password };
            var jsonContent = new StringContent(JsonConvert.SerializeObject(loginRequest), Encoding.UTF8, "application/json");

            var client = _httpClientFactory.CreateClient();
            var response = await client.PostAsync(_config["ApiBaseUrl"] + "/api/Login", jsonContent);

            if (!response.IsSuccessStatusCode)
            {
                ViewBag.Error = "Email or Password is incorrect.";
                return View();
            }

            var result = JsonConvert.DeserializeObject<LoginResponse>(await response.Content.ReadAsStringAsync());

            // ✅ Giải mã token
            var handler = new JwtSecurityTokenHandler();
            var token = handler.ReadJwtToken(result.Token);
            var claims = token.Claims.ToList();
            claims.Add(new Claim("jwt", result.Token));


            // ✅ Add claim chứa token để dùng cho API gọi sau này
            claims.Add(new Claim("jwt", result.Token));

            var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            var principal = new ClaimsPrincipal(identity);

            await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal);

            // ✅ Chuyển hướng đúng trang theo Role
            return result.Role == "Admin"
                ? RedirectToAction("Index", "Admin")
                : RedirectToAction("Index", "Home");
        }


        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Register(RegisterViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var client = _httpClientFactory.CreateClient();

            var json = JsonConvert.SerializeObject(model);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await client.PostAsync("http://localhost:5001/api/Register", content);

            if (response.IsSuccessStatusCode)
            {
                // Đăng ký thành công → chuyển đến trang Login
                return RedirectToAction("Login", "Account");
            }

            // Lấy thông báo lỗi trả về từ API
            var error = await response.Content.ReadAsStringAsync();
            ViewBag.Error = error;

            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> Logout()
        {
            // Xoá cookie xác thực
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);

            // Quay về trang chủ
            return RedirectToAction("Index", "Home");
        }

    }
}
