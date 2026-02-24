using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TrendHive.Web.Models
{
    public class Product
    {
        public int ProductId { get; set; }   // Primary Key

        [Required]
        [MaxLength(150)]
        public string ProductName { get; set; }

        [MaxLength(500)]
        public string ProductDescription { get; set; }

        [Required]
        [Precision(18, 2)]
        public decimal ProductPrice { get; set; }

        public int StockQuantity { get; set; }

        [MaxLength(300)]
        public string? ImageUrl { get; set; }


        [NotMapped]
        public IFormFile ImageFile { get; set; }


        public bool IsTrending { get; set; }   // Show in trending section

        public bool IsNewArrival { get; set; } = false; // NEW: For new arrivals section

        public bool IsFeatured { get; set; } = false; // Optional: featured products on homepage

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public DateTime? AvailableFrom { get; set; } // Optional: product launch date
    }
}
