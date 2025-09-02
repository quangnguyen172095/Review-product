using API.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LoginController : ControllerBase
    {
        private readonly AssPrnContext _context;
        private readonly IConfiguration _config;

        public LoginController(AssPrnContext context, IConfiguration config)
        {
            _context = context;
            _config = config;
        }

        [HttpPost]
        public async Task<IActionResult> Login([FromBody] LoginRequest request)
        {
            if (request == null || string.IsNullOrEmpty(request.Email) || string.IsNullOrEmpty(request.Password))
            {
                return BadRequest("Invalid request.");
            }

            // Kiểm tra admin
            var admin = await _context.Admins
                .SingleOrDefaultAsync(a => a.AdminEmail == request.Email && a.AdminPassword == request.Password);

            if (admin != null)
            {
                var token = GenerateJwtToken(admin.AdminId.ToString(), admin.AdminName, "Admin");
                return Ok(new { Token = token, Role = "Admin" });
            }

            // Kiểm tra user
            var user = await _context.Users
                .SingleOrDefaultAsync(u => u.UserEmail == request.Email && u.UserPassword == request.Password);

            if (user == null)
            {
                return Unauthorized("Email or Password not correct.");
            }

            var userToken = GenerateJwtToken(user.UserId.ToString(), user.UserName, "User");
            return Ok(new { Token = userToken, Role = "User" });
        }

        private string GenerateJwtToken(string userId, string userName, string role)
        {
            var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config["Jwt:Key"]));
            var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);

            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, userId),
                new Claim(ClaimTypes.Name, userName),
                new Claim(ClaimTypes.Role, role)
            };

            var token = new JwtSecurityToken(
                _config["Jwt:Issuer"],
                _config["Jwt:Audience"],
                claims,
                expires: DateTime.UtcNow.AddHours(1),
                signingCredentials: credentials
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
    public class LoginRequest
    {
        public string Email { get; set; }
        public string Password { get; set; }
    }
}
