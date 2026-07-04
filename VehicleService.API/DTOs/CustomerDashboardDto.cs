using System.ComponentModel.DataAnnotations;

namespace VehicleService.API.DTOs
{
    public class CustomerDashboardDto
    {
        [Required]
        public CustomerDto Customer { get; set; } = new();

        public List<AddAdvertisementDto> Advertisements { get; set; } = new();

        public List<AddVehicleDto> Vehicles { get; set; } = new();

        public List<AddServiceCategoryDto> Services { get; set; } = new();

        public List<BookingDto> Bookings { get; set; } = new();
    }
}
