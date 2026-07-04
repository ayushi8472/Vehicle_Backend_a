using System.ComponentModel.DataAnnotations;

namespace VehicleService.API.DTOs
{
    public class CustomerDto
    {
        public int CustomerId { get; set; }

        [Required]
        [StringLength(100)]
        public string Name { get; set; } = string.Empty;

        [Required]
        [Phone]
        public string MobileNumber { get; set; } = string.Empty;

        public string? Email { get; set; }

        public string? ProfileImageUrl { get; set; }
    }
}
