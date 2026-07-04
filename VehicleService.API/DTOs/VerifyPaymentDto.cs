using System.ComponentModel.DataAnnotations;

namespace VehicleService.API.DTOs
{
    public class VerifyPaymentDto
    {
        [Required(ErrorMessage = "Booking Id is required")]
        [Range(1, int.MaxValue,
            ErrorMessage = "Invalid Booking Id")]
        public int BookingId { get; set; }

        [Required(ErrorMessage = "Payment Id is required")]
        [StringLength(100)]
        public string PaymentId { get; set; }

        [Required(ErrorMessage = "Payment Method is required")]
        [StringLength(50)]
        public string PaymentMethod { get; set; }
    }
}