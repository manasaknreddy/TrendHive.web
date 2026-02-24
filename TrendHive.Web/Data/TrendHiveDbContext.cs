using Microsoft.EntityFrameworkCore;
using TrendHive.Web.Models;

namespace TrendHive.Web.Data
{
    public class TrendHiveDbContext : DbContext
    {
        public TrendHiveDbContext(DbContextOptions<TrendHiveDbContext> options)
            : base(options)

        {

        }
        public DbSet<Product> Products { get; set; }
        public DbSet<HomeSlider> HomeSliders { get; set; }
        public DbSet<Cart> Cart { get; set; }



    }
}
