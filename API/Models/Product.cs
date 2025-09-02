using System;
using System.Collections.Generic;

namespace API.Models
{
    public partial class Product
    {
        public Product()
        {
            Ratings = new HashSet<Rating>();
            Suggestions = new HashSet<Suggestion>();
        }

        public int ProductId { get; set; }
        public string ProductName { get; set; } = null!;
        public string? ProductDescription { get; set; }
        public string? ProductImageUrl { get; set; }
        public decimal? Price { get; set; }
        public int? AdminId { get; set; }
        public int? CategoryId { get; set; }
        public DateTime UploadDate { get; set; }
        public string? ImageDetail1 { get; set; }
        public string? ImageDetail2 { get; set; }
        public string? ImageDetail3 { get; set; }
        public string? Text1 { get; set; }
        public string? Text2 { get; set; }
        public string? Text3 { get; set; }

        public virtual Admin? Admin { get; set; }
        public virtual Category? Category { get; set; }
        public virtual ICollection<Rating> Ratings { get; set; }
        public virtual ICollection<Suggestion> Suggestions { get; set; }
    }
}
