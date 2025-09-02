using API.Models;
using API.ModelView;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Admin")]
    public class AdminProductController : ControllerBase
    {
        private readonly AssPrnContext _context;

        public AdminProductController(AssPrnContext context)
        {
            _context = context;
        }

        [HttpPost]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> CreateProduct([FromForm] AdminProductRequest request)
        {
            if (request == null || string.IsNullOrEmpty(request.ProductName) || request.CategoryId <= 0)
            {
                return BadRequest("Invalid request.");
            }

            // Kiểm tra danh mục tồn tại
            var category = await _context.Categories.FindAsync(request.CategoryId);
            if (category == null)
            {
                return NotFound("Category not found.");
            }

            // Lưu ảnh
            var productImageUrl = request.MainImage != null ? await SaveImageAsync(request.MainImage) : null;
            var imageDetail1 = request.DetailImage1 != null ? await SaveImageAsync(request.DetailImage1) : null;
            var imageDetail2 = request.DetailImage2 != null ? await SaveImageAsync(request.DetailImage2) : null;
            var imageDetail3 = request.DetailImage3 != null ? await SaveImageAsync(request.DetailImage3) : null;

            var adminIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(adminIdClaim)) return Unauthorized("Missing admin ID");

            int adminId = int.Parse(adminIdClaim);


            // Tạo sản phẩm mới
            var newProduct = new Product
            {
                ProductName = request.ProductName,
                ProductDescription = request.ProductDescription,
                Price = request.Price,
                AdminId = adminId,
                CategoryId = request.CategoryId,
                ProductImageUrl = productImageUrl,
                ImageDetail1 = imageDetail1,
                ImageDetail2 = imageDetail2,
                ImageDetail3 = imageDetail3,
                Text1 = request.Text1,
                Text2 = request.Text2,
                Text3 = request.Text3,
                UploadDate = DateTime.Now
            };

            _context.Products.Add(newProduct);
            await _context.SaveChangesAsync();

            return Ok(new { Message = "Product created successfully!", ProductId = newProduct.ProductId });
        }

        [HttpPut("{productId}")]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> UpdateProduct(int productId, [FromForm] AdminProductRequest request)
        {
            var productToUpdate = await _context.Products.FindAsync(productId);
            if (productToUpdate == null)
            {
                return NotFound("Product not found.");
            }

            // Cập nhật thông tin sản phẩm
            productToUpdate.ProductName = request.ProductName;
            productToUpdate.ProductDescription = request.ProductDescription;
            productToUpdate.Price = request.Price;
            productToUpdate.CategoryId = request.CategoryId;
            productToUpdate.Text1 = request.Text1;
            productToUpdate.Text2 = request.Text2;
            productToUpdate.Text3 = request.Text3;

            // Nếu có ảnh mới, thay thế ảnh cũ
            if (request.MainImage != null)
            {
                productToUpdate.ProductImageUrl = await SaveImageAsync(request.MainImage);
            }
            if (request.DetailImage1 != null)
            {
                productToUpdate.ImageDetail1 = await SaveImageAsync(request.DetailImage1);
            }
            if (request.DetailImage2 != null)
            {
                productToUpdate.ImageDetail2 = await SaveImageAsync(request.DetailImage2);
            }
            if (request.DetailImage3 != null)
            {
                productToUpdate.ImageDetail3 = await SaveImageAsync(request.DetailImage3);
            }

            await _context.SaveChangesAsync();
            return Ok(new { Message = "Product updated successfully!" });
        }

        private async Task<string> SaveImageAsync(IFormFile image)
        {
            var fileName = $"{Path.GetFileNameWithoutExtension(image.FileName)}_{Guid.NewGuid()}{Path.GetExtension(image.FileName)}";

            // Lưu ở API
            var apiImagePath = Path.Combine("wwwroot", "images", fileName);
            using (var stream = new FileStream(apiImagePath, FileMode.Create))
            {
                await image.CopyToAsync(stream);
            }

            // 💡 Copy sang WebApp/wwwroot/Images
            var webAppPath = Path.Combine("..", "WebApp", "wwwroot", "Images", fileName); // relative path
            if (!Directory.Exists(Path.GetDirectoryName(webAppPath)))
            {
                Directory.CreateDirectory(Path.GetDirectoryName(webAppPath)!);
            }
            System.IO.File.Copy(apiImagePath, webAppPath, overwrite: true);

            return fileName;
        }


        [HttpGet("categories")]
        public async Task<IActionResult> GetCategories()
        {
            var categories = await _context.Categories
                .Select(c => new {
                    c.CategoryId,
                    c.CategoryName
                })
                .ToListAsync();

            return Ok(categories);
        }

    }
}
