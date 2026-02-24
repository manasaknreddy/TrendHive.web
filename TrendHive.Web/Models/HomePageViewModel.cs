namespace TrendHive.Web.Models
{
    public class HomePageViewModel
    {
        public List<HomeSlider> Slides { get; set; }

        // Products marked as new arrivals
        public List<Product> NewArrivals { get; set; }

        // Products marked as featured
        public List<Product> FeaturedProducts { get; set; }

        // Products marked as trending (optional)
        public List<Product> TrendingProducts { get; set; }
    }
}
