using Microsoft.AspNetCore.Mvc;
using TrendHive.Web.Data;
using Microsoft.EntityFrameworkCore;
using TrendHive.Web.Models;

namespace TrendHive.Web.Controllers
{
    public class CollectionController : Controller
    {

        private readonly TrendHiveDbContext _context;

        public CollectionController(TrendHiveDbContext context)
        {
            _context = context;
        }

        // USER COLLECTION PAGE
        public async Task<IActionResult> Index()
        {
            var products = await _context.Products
                                         .OrderByDescending(p => p.CreatedAt)
                                         .ToListAsync();

            return View(products);
        }

    }
}
