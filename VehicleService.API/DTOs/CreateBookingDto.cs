using System.ComponentModel.DataAnnotations;

namespace VehicleService.API.DTOs
{
    public class CreateBookingDto
    {
        public int Id { get; set; }
        [Required(ErrorMessage = "Vehicle is required")]
        [Range(1, int.MaxValue)]
        public int VehicleId { get; set; }

        [Required(ErrorMessage = "Service Category is required")]
        [Range(1, int.MaxValue)]
        public int ServiceCategoryId { get; set; }

        [Required(ErrorMessage = "Booking date is required")]
        public DateTime BookingDate { get; set; }

        [Required(ErrorMessage = "Time slot is required")]
        [StringLength(50)]
        public string TimeSlot { get; set; }

        [Required(ErrorMessage = "Pickup address is required")]
        [StringLength(500)]
        public string PickupAddress { get; set; }
    }
}