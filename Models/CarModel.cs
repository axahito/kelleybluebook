using System.ComponentModel.DataAnnotations;

namespace kelleybluebook.Models
{
    public class CarModel
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(150)]
        public string Name { get; set; } = null!;

        [Range(1900, 2100)]
        public int Year { get; set; }

        [Range(50, 10000)]
        public int EngineCc { get; set; }

        // FK
        public int BrandId { get; set; }
        public CarBrand? Brand { get; set; }

        public ICollection<PriceContribution>? PriceContributions { get; set; }
    }
}
