using System.ComponentModel.DataAnnotations;

namespace kelleybluebook.Models
{
    public class CarBrand
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(100)]
        public string Name { get; set; } = null!;

        public ICollection<CarModel>? Models { get; set; }
    }
}
