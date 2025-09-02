namespace WebApp.Models
{
    public class AdminProductViewModel
    {
        public int ProductId { get; set; }
        public string ProductName { get; set; }
        public string ProductDescription { get; set; }
        public decimal Price { get; set; }
        public int CategoryId { get; set; }
        public string? Text1 { get; set; }
        public string? Text2 { get; set; }
        public string? Text3 { get; set; }

        public IFormFile? MainImage { get; set; }
        public IFormFile? DetailImage1 { get; set; }
        public IFormFile? DetailImage2 { get; set; }
        public IFormFile? DetailImage3 { get; set; }
    }
}
