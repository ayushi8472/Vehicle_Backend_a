using System.ComponentModel.DataAnnotations;
using VehicleService.API.Models;

namespace VehicleService.API.DTOs
{
    public class AddReviewDto
    {
        [Required]
        public int BookingId { get; set; }

        [Range(1, 5)]
        public int Rating { get; set; }

        [MaxLength(500)]
        public string? ReviewText { get; set; }
    }
}
