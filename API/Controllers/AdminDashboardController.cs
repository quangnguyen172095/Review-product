using API.Models;
using API.ModelView;
using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Admin")]
    public class AdminDashboardController : ControllerBase
    {
        private readonly AssPrnContext _context;
        private readonly IMapper _mapper;

        public AdminDashboardController(AssPrnContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        // Lấy danh sách sản phẩm
        [HttpGet("products")]
        public async Task<IActionResult> GetProducts()
        {
            var products = await _context.Products
                .Include(p => p.Category)
                .OrderByDescending(p => p.UploadDate)
                .ToListAsync();

            var ratings = await _context.Ratings.ToListAsync();
            var productVMs = _mapper.Map<List<ProductViewModel>>(products);
            foreach (var vm in productVMs)
            {
                vm.AverageRating = ratings
                    .Where(r => r.ProductId == vm.ProductId)
                    .Average(r => (double?)r.Rating1) ?? 0;
            }

            return Ok(productVMs);
        }

        [HttpDelete("products/{productId}")]
        public async Task<IActionResult> DeleteProduct(int productId)
        {
            var product = await _context.Products.FindAsync(productId);
            if (product == null)
            {
                return NotFound("Product not found.");
            }

            _context.Products.Remove(product);
            await _context.SaveChangesAsync();

            return Ok(new { Message = "Product deleted successfully!" });
        }

        // Lấy danh sách báo cáo bình luận
        [HttpGet("reports")]
        public async Task<IActionResult> GetReports()
        {
            var reports = await _context.Reports
                .Include(r => r.User)
                .Include(r => r.Rating)
                .ThenInclude(r => r.Product) // Đảm bảo Rating có thể truy cập Product
                .Select(r => new
                {
                    ReportId = r.ReportId,
                    CommentId = r.RatingId,
                    UserId = r.UserId,
                    UserName = r.User != null ? r.User.UserName : "Anonymous",
                    CommentUserName = r.Rating != null && r.Rating.User != null ? r.Rating.User.UserName : "Anonymous",
                    ProductName = r.Rating != null && r.Rating.Product != null ? r.Rating.Product.ProductName : "Unknown Product",
                    ReportDate = r.ReportDate ?? DateTime.MinValue, // Chuyển đổi DateTime? sang DateTime
                    CommentText = r.Rating != null ? r.Rating.Comment : "No comment"
                })
                .ToListAsync();

            return Ok(reports);
        }

        // Lấy danh sách người dùng
        [HttpGet("users")]
        public async Task<IActionResult> GetUsers()
        {
            var users = await _context.Users
                .Select(u => new
                {
                    UserId = u.UserId,
                    UserName = u.UserName,
                    UserEmail = u.UserEmail
                })
                .ToListAsync();

            return Ok(users);
        }

        // Xóa báo cáo và bình luận liên quan
        [HttpDelete("reports/{reportId}")]
        public async Task<IActionResult> DeleteReport(int reportId)
        {
            var report = await _context.Reports
                .Include(r => r.Rating)
                .FirstOrDefaultAsync(r => r.ReportId == reportId);

            if (report == null)
            {
                return NotFound("Report not found.");
            }

            var rating = report.Rating;

            _context.Reports.Remove(report);

            if (rating != null)
            {
                _context.Ratings.Remove(rating);
            }

            await _context.SaveChangesAsync();
            return Ok(new { Message = "Report and comment deleted successfully." });
        }
    }
}
