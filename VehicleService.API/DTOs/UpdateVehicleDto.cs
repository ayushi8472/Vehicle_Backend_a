using System.ComponentModel.DataAnnotations;

namespace VehicleService.API.DTOs
{
    public class UpdateVehicleDto
    {
        [Required(ErrorMessage = "Vehicle Id is required")]
        [Range(1, int.MaxValue,
            ErrorMessage = "Invalid Vehicle Id")]
        public int Id { get; set; }

        [Required(ErrorMessage = "Vehicle number is required")]
        [StringLength(15,
            MinimumLength = 6,
            ErrorMessage = "Vehicle number must be between 6 and 15 characters")]
        public string VehicleNumber { get; set; }

        [Required(ErrorMessage = "Brand is required")]
        [StringLength(50,
            MinimumLength = 2,
            ErrorMessage = "Brand must be between 2 and 50 characters")]
        public string Brand { get; set; }

        [Required(ErrorMessage = "Model is required")]
        [StringLength(50,
            MinimumLength = 1,
            ErrorMessage = "Model must be between 1 and 50 characters")]
        public string Model { get; set; }

        [Required(ErrorMessage = "Fuel type is required")]
        public string FuelType { get; set; }

        [Required(ErrorMessage = "Vehicle type is required")]
        public string VehicleType { get; set; }

        [Required(ErrorMessage = "RC Number is required")]
        [StringLength(30,
            MinimumLength = 5,
            ErrorMessage = "RC Number must be between 5 and 30 characters")]
        public string RCNumber { get; set; }
    }
}