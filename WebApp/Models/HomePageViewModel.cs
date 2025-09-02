namespace WebApp.Models
{
    public class HomePageViewModel
    {
        public List<ProductViewModel> Products { get; set; } = new();
        public List<Category> Categories { get; set; } = new();
        public int? SelectedCategoryId { get; set; }
        public string SelectedPriceRange { get; set; }

    }
}
