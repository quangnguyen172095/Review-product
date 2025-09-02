using System;
using System.Collections.Generic;

namespace API.Models
{
    public partial class Report
    {
        public int ReportId { get; set; }
        public int RatingId { get; set; }
        public int UserId { get; set; }
        public DateTime? ReportDate { get; set; }

        public virtual Rating Rating { get; set; } = null!;
        public virtual User User { get; set; } = null!;
    }
}
