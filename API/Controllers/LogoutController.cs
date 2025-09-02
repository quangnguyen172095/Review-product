using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LogoutController : ControllerBase
    {
        [HttpPost]
        [Authorize]
        public async Task<IActionResult> Logout()
        {
            return Ok("Logout successful. Please clear your token on client-side.");
        }
    }
}
