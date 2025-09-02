namespace WebApp.Models
{
    public class ProductDetailViewModel
    {
        public int ProductId { get; set; }
        public string ProductName { get; set; }
        public string ProductDescription { get; set; }
        public string ProductImageUrl { get; set; }
        public decimal Price { get; set; }
        public DateTime UploadDate { get; set; }
        public string ImageDetail1 { get; set; }
        public string ImageDetail2 { get; set; }
        public string ImageDetail3 { get; set; }
        public string Text1 { get; set; }
        public string Text2 { get; set; }
        public string Text3 { get; set; }
        public string CategoryName { get; set; }
        public double AverageRating { get; set; }

        public List<CommentViewModel> Comments { get; set; } = new();
    }
}
