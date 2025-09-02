using API.Models;
using API.ModelView;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RegisterController : ControllerBase
    {
        private readonly AssPrnContext _context;

        public RegisterController(AssPrnContext context)
        {
            _context = context;
        }

        [HttpPost]
        public async Task<IActionResult> Register([FromBody] RegisterRequest request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState); // Tự động trả về lỗi theo annotation
            }

            // Kiểm tra username đã tồn tại chưa
            var existingUserName = await _context.Users
                .AnyAsync(u => u.UserName == request.UserName);
            if (existingUserName)
            {
                return BadRequest("User name is already taken.");
            }

            // Kiểm tra email đã tồn tại chưa
            var existingUserEmail = await _context.Users
                .AnyAsync(u => u.UserEmail == request.UserEmail);
            if (existingUserEmail)
            {
                return BadRequest("Email is already registered.");
            }

            // Thêm user mới vào database
            var newUser = new User
            {
                UserName = request.UserName,
                UserEmail = request.UserEmail,
                UserPassword = request.UserPassword
            };

            _context.Users.Add(newUser);
            await _context.SaveChangesAsync();

            return Ok("User registered successfully.");
        }
    }
}
