using System;
using System.Collections.Generic;

namespace API.Models
{
    public partial class Rating
    {
        public Rating()
        {
            Reports = new HashSet<Report>();
        }

        public int RatingId { get; set; }
        public int? UserId { get; set; }
        public int? ProductId { get; set; }
        public int? Rating1 { get; set; }
        public string? Comment { get; set; }
        public DateTime? RatingDate { get; set; }

        public virtual Product? Product { get; set; }
        public virtual User? User { get; set; }
        public virtual ICollection<Report> Reports { get; set; }
    }
}
