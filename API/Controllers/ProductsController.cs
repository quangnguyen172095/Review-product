using API.Models;
using API.ModelView;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OData.Query;
using Microsoft.EntityFrameworkCore;

namespace API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductsController : ControllerBase
    {
        private readonly AssPrnContext _context;

        public ProductsController(AssPrnContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<ProductViewModel>>> GetProducts(int? categoryId, string priceRange)
        {
            var products = await _context.Products.Include(p => p.Category).ToListAsync();
            var ratings = await _context.Ratings.ToListAsync();

            if (categoryId.HasValue)
            {
                products = products.Where(p => p.CategoryId == categoryId.Value).ToList();
            }

            if (!string.IsNullOrEmpty(priceRange))
            {
                products = FilterByPrice(products, priceRange);
            }

            var result = products.Select(p => new ProductViewModel
            {
                ProductId = p.ProductId,
                ProductName = p.ProductName,
                ProductDescription = p.ProductDescription,
                ProductImageUrl = p.ProductImageUrl,
                Price = p.Price ?? 0,
                UploadDate = p.UploadDate,
                CategoryName = p.Category != null ? p.Category.CategoryName : "Unknown",
                AverageRating = ratings.Where(r => r.ProductId == p.ProductId).Average(r => (double?)r.Rating1) ?? 0
            }).ToList();

            return Ok(result);
        }

        [HttpGet("categories")]
        public async Task<ActionResult<IEnumerable<Category>>> GetCategories()
        {
            var categories = await _context.Categories.ToListAsync();
            return Ok(categories);
        }

        private List<Product> FilterByPrice(List<Product> products, string priceRange)
        {
            return priceRange switch
            {
                "under-500" => products.Where(p => p.Price < 500).ToList(),
                "500-1000" => products.Where(p => p.Price >= 500 && p.Price <= 1000).ToList(),
                "1000-1500" => products.Where(p => p.Price >= 1000 && p.Price <= 1500).ToList(),
                "1500-2000" => products.Where(p => p.Price >= 1500 && p.Price <= 2000).ToList(),
                _ => products
            };
        }

        [HttpGet("all")]
        public async Task<ActionResult<IEnumerable<ProductViewModel>>> GetAllProducts()
        {
            var products = await _context.Products.Include(p => p.Category).ToListAsync();
            var ratings = await _context.Ratings.ToListAsync();

            var result = products.Select(p => new ProductViewModel
            {
                ProductId = p.ProductId,
                ProductName = p.ProductName,
                ProductDescription = p.ProductDescription,
                ProductImageUrl = p.ProductImageUrl,
                Price = p.Price ?? 0,
                UploadDate = p.UploadDate,
                CategoryName = p.Category != null ? p.Category.CategoryName : "Unknown",
                AverageRating = ratings.Where(r => r.ProductId == p.ProductId).Average(r => (double?)r.Rating1) ?? 0
            }).ToList();

            return Ok(result);
        }

        [HttpGet("by-category/{categoryId}")]
        public async Task<ActionResult<IEnumerable<ProductViewModel>>> GetProductsByCategory(int categoryId)
        {
            var products = await _context.Products
                .Include(p => p.Category)
                .Where(p => p.CategoryId == categoryId)
                .ToListAsync();

            var ratings = await _context.Ratings.ToListAsync();

            var result = products.Select(p => new ProductViewModel
            {
                ProductId = p.ProductId,
                ProductName = p.ProductName,
                ProductDescription = p.ProductDescription,
                ProductImageUrl = p.ProductImageUrl,
                Price = p.Price ?? 0,
                UploadDate = p.UploadDate,
                CategoryName = p.Category != null ? p.Category.CategoryName : "Unknown",
                AverageRating = ratings
                    .Where(r => r.ProductId == p.ProductId)
                    .Average(r => (double?)r.Rating1) ?? 0
            }).ToList();

            return Ok(result);
        }

        [HttpGet("odata")]
        [EnableQuery]
        public IQueryable<ProductViewModel> GetODataProducts()
        {
            var result = _context.Products
                .Include(p => p.Category)
                .Select(p => new ProductViewModel
                {
                    ProductId = p.ProductId,
                    ProductName = p.ProductName,
                    ProductDescription = p.ProductDescription,
                    ProductImageUrl = p.ProductImageUrl,
                    Price = p.Price ?? 0,
                    UploadDate = p.UploadDate,
                    CategoryName = p.Category != null ? p.Category.CategoryName : "Unknown",
                    AverageRating = _context.Ratings
                        .Where(r => r.ProductId == p.ProductId)
                        .Average(r => (double?)r.Rating1) ?? 0
                });

            return result;
        }



    }

}
