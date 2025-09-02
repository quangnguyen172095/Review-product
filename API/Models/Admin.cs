using System;
using System.Collections.Generic;

namespace API.Models
{
    public partial class Admin
    {
        public Admin()
        {
            Products = new HashSet<Product>();
        }

        public int AdminId { get; set; }
        public string AdminName { get; set; } = null!;
        public string AdminEmail { get; set; } = null!;
        public string AdminPassword { get; set; } = null!;

        public virtual ICollection<Product> Products { get; set; }
    }
}
