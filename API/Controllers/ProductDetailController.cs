using API.Models;
using API.ModelView;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductDetailController : ControllerBase
    {
        private readonly AssPrnContext _context;

        public ProductDetailController(AssPrnContext context)
        {
            _context = context;
        }

        // 📌 API 1: Lấy chi tiết sản phẩm theo ID
        [HttpGet("{id}")]
        public async Task<ActionResult<ProductViewModel>> GetProductDetail(int id)
        {
            var product = await _context.Products
                .Include(p => p.Category)
                .Where(p => p.ProductId == id)
                .Select(p => new ProductViewModel
                {
                    ProductId = p.ProductId,
                    ProductName = p.ProductName,
                    ProductDescription = p.ProductDescription,
                    ProductImageUrl = p.ProductImageUrl,
                    Price = p.Price ?? 0,
                    UploadDate = p.UploadDate,
                    CategoryName = p.Category != null ? p.Category.CategoryName : "Unknown",
                    ImageDetail1 = p.ImageDetail1,
                    ImageDetail2 = p.ImageDetail2,
                    ImageDetail3 = p.ImageDetail3,
                    Text1 = p.Text1,
                    Text2 = p.Text2,
                    Text3 = p.Text3,
                    AverageRating = _context.Ratings
                        .Where(r => r.ProductId == p.ProductId)
                        .Average(r => (double?)r.Rating1) ?? 0
                })
                .FirstOrDefaultAsync();

            if (product == null)
            {
                return NotFound();
            }

            return Ok(product);
        }

        // 📌 API 2: Gửi bình luận
        [HttpPost("comment")]
        public async Task<IActionResult> SubmitComment([FromBody] CommentRequest request)
        {
            if (request == null || request.ProductId <= 0 || string.IsNullOrEmpty(request.Comment))
            {
                return BadRequest("Invalid request.");
            }

            int? userId = null;
            var user = await _context.Users.FirstOrDefaultAsync(u => u.UserName == request.UserName);
            if (user != null)
            {
                userId = user.UserId;
            }

            var newComment = new Rating
            {
                UserId = userId,
                ProductId = request.ProductId,
                Rating1 = request.Rating,
                Comment = request.Comment,
                RatingDate = DateTime.Now
            };

            _context.Ratings.Add(newComment);
            await _context.SaveChangesAsync();

            return Ok("Comment submitted successfully.");
        }


        // 📌 API 3: Báo cáo bình luận
        [HttpPost("report")]
        public async Task<IActionResult> ReportComment([FromBody] ReportRequest request)
        {
            if (request == null || request.RatingId <= 0 || string.IsNullOrEmpty(request.UserName))
            {
                return BadRequest("Invalid request.");
            }

            var user = await _context.Users.FirstOrDefaultAsync(u => u.UserName == request.UserName);
            if (user == null)
            {
                return Unauthorized("User not found.");
            }

            var comment = await _context.Ratings.FindAsync(request.RatingId);
            if (comment == null)
            {
                return NotFound("Comment not found.");
            }

            var existingReport = await _context.Reports
                .FirstOrDefaultAsync(r => r.RatingId == request.RatingId && r.UserId == user.UserId);

            if (existingReport != null)
            {
                return BadRequest("You have already reported this comment.");
            }

            var report = new Report
            {
                RatingId = request.RatingId,
                UserId = user.UserId,
                ReportDate = DateTime.Now
            };

            _context.Reports.Add(report);
            await _context.SaveChangesAsync();

            return Ok("Report submitted successfully.");
        }

        // 📌 API 4: Lấy danh sách bình luận của sản phẩm
        [HttpGet("{id}/comments")]
        public async Task<ActionResult<IEnumerable<CommentViewModel>>> GetComments(int id)
        {
            var comments = await _context.Ratings
                .Include(r => r.User)
                .Where(r => r.ProductId == id)
                .Select(r => new CommentViewModel
                {
                    RatingId = r.RatingId,
                    UserId = r.UserId,
                    UserName = r.UserId == null ? "Anonymous" : r.User.UserName,
                    Rating = r.Rating1 ?? 0,
                    CommentText = r.Comment,
                    CommentDate = r.RatingDate
                })
                .ToListAsync();

            if (!comments.Any())
            {
                return NotFound("No comments found for this product.");
            }

            return Ok(comments);
        }
    }
}
