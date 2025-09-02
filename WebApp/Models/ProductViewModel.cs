namespace WebApp.Models
{
    public class ProductViewModel
    {
        public int ProductId { get; set; }
        public string ProductName { get; set; }
        public string ProductDescription { get; set; }
        public string ProductImageUrl { get; set; }
        public decimal Price { get; set; }
        public DateTime UploadDate { get; set; }
        public string CategoryName { get; set; }
        public double AverageRating { get; set; }
    }
}
