using System.ComponentModel.DataAnnotations;

namespace VehicleService.API.DTOs
{
    public class AssignBookingToPartnerDto
    {
        [Required(ErrorMessage = "Booking Id is required")]
        [Range(1, int.MaxValue,
            ErrorMessage = "Invalid Booking Id")]
        public int BookingId { get; set; }

        [Required(ErrorMessage = "Partner Id is required")]
        [Range(1, int.MaxValue,
            ErrorMessage = "Invalid Partner Id")]
        public int PartnerId { get; set; }
    }
}