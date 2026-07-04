using System.ComponentModel.DataAnnotations;

namespace VehicleService.API.DTOs
{
    public class CreatePaymentOrderDto
    {
        [Required(ErrorMessage = "Booking Id is required")]
        [Range(1, int.MaxValue,
            ErrorMessage = "Invalid Booking Id")]
        public int BookingId { get; set; }
    }
}