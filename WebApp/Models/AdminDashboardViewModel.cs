namespace WebApp.Models
{
    public class AdminDashboardViewModel
    {
        public string Show { get; set; } = "products";

        public List<ProductViewModel> Products { get; set; } = new();
        public List<ReportViewModel> Reports { get; set; } = new();
        public List<UserViewModel> Users { get; set; } = new();
    }
}
