using System.ComponentModel.DataAnnotations;

namespace VehicleService.API.DTOs
{
    public class UpdatePartnerBookingStatusDto
    {
        [Required(ErrorMessage = "Booking Id is required")]
        [Range(1, int.MaxValue)]
        public int BookingId { get; set; }

        [Required(ErrorMessage = "Status is required")]
        public string Status { get; set; }

        [StringLength(500)]
        public string? Remarks { get; set; }
    }
}