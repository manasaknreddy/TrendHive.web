using System.ComponentModel.DataAnnotations;


namespace TrendHive.Web.Models
{
    public class HomeSlider
    {
        public int Id { get; set; }

        [Required]
        public string ImageUrl { get; set; }

        public string Title { get; set; }

        public bool IsActive { get; set; }

        public int DisplayOrder { get; set; }

        public string Description { get; set; }
    }
}
