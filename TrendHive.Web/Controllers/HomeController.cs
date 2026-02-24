using Microsoft.AspNetCore.Mvc;
using TrendHive.Web.Data;
using TrendHive.Web.Models;
using Microsoft.EntityFrameworkCore;
using System.Linq;

namespace TrendHive.Web.Controllers
{
    public class HomeController : Controller
    {
        private readonly TrendHiveDbContext _context;

        public HomeController(TrendHiveDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            // Fetch active sliders ordered by DisplayOrder
            var sliders = _context.HomeSliders
                                  .Where(s => s.IsActive)
                                  .OrderBy(s => s.DisplayOrder)
                                  .ToList();

            // Fetch New Arrivals (based on AvailableFrom or IsNewArrival flag)
            //the condition .Where(p => !p.IsNewArrival) ---> it returns false  .Where(p => p.IsNewArrival)---->this returns true

            var newArrivals = _context.Products
                                      .Where(p => p.IsNewArrival)
                                      .OrderByDescending(p => p.AvailableFrom)
                                      .ToList();

            // Fetch Trending Products
            var trendingProducts = _context.Products
                                           .Where(p => p.IsTrending)
                                           .OrderByDescending(p => p.CreatedAt)
                                           .ToList();

            // Fetch top 8 Featured Products
            var featuredProducts = _context.Products
                                           .Where(p => p.IsFeatured)           // Only featured products
                                           .OrderByDescending(p => p.CreatedAt) // Newest first
                                           .Take(8)                             // Limit to 8 products
                                           .ToList();




            // Create HomePageViewModel
            var homeModel = new HomePageViewModel
            {
                Slides = sliders,
                NewArrivals = newArrivals,
                TrendingProducts = trendingProducts,
                FeaturedProducts = featuredProducts
            };

            return View(homeModel);
        }
    }
}
