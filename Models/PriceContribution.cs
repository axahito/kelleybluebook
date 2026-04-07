using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace kelleybluebook.Models
{
    public enum TransmissionType
    {
        Manual = 0,
        Automatic = 1
    }

    public enum ContributionStatus
    {
        Pending = 0,
        Approved = 1,
        Rejected = 2
    }

    public class PriceContribution
    {
        public int Id { get; set; }

        [Required]
        [Column(TypeName = "decimal(18,2)")]
        [Range(0, double.MaxValue)]
        public decimal Price { get; set; }

        [Range(0, int.MaxValue)]
        public int MileageKm { get; set; }

        [Range(1, 5)]
        public int Condition { get; set; }

        [Required]
        public TransmissionType Transmission { get; set; }

        [Required]
        [MaxLength(100)]
        public string Province { get; set; } = null!;

        [Required]
        [MaxLength(100)]
        public string City { get; set; } = null!;

        [Required]
        public ContributionStatus Status { get; set; } = ContributionStatus.Pending;

        public DateTime? DateOfTransaction { get; set; }

        // Foreign keys
        public int CarModelId { get; set; }
        public CarModel? CarModel { get; set; }

        public string? ApplicationUserId { get; set; }
        public ApplicationUser? ApplicationUser { get; set; }
    }
}
