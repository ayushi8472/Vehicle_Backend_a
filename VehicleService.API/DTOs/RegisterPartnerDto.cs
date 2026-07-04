using System.ComponentModel.DataAnnotations;

namespace VehicleService.API.DTOs
{
    public class RegisterPartnerDto
    {
        [Required(ErrorMessage = "Shop name is required")]
        [StringLength(100,
            MinimumLength = 3,
            ErrorMessage = "Shop name must be between 3 and 100 characters")]
        public string ShopName { get; set; }

        [Required(ErrorMessage = "Owner name is required")]
        [StringLength(100,
            MinimumLength = 3,
            ErrorMessage = "Owner name must be between 3 and 100 characters")]
        public string OwnerName { get; set; }

        [Required(ErrorMessage = "Phone number is required")]
        [RegularExpression(@"^[6-9]\d{9}$",
            ErrorMessage = "Please enter a valid 10 digit mobile number")]
        public string Phone { get; set; }

        [Required(ErrorMessage = "Address is required")]
        [StringLength(500,
            MinimumLength = 5,
            ErrorMessage = "Address must be between 5 and 500 characters")]
        public string Address { get; set; }

        [Required(ErrorMessage = "City is required")]
        [StringLength(100,
            MinimumLength = 2,
            ErrorMessage = "City must be between 2 and 100 characters")]
        public string City { get; set; }

        [Required(ErrorMessage = "Latitude is required")]
        [Range(-90, 90,
            ErrorMessage = "Latitude must be between -90 and 90")]
        public decimal Latitude { get; set; }

        [Required(ErrorMessage = "Longitude is required")]
        [Range(-180, 180,
            ErrorMessage = "Longitude must be between -180 and 180")]
        public decimal Longitude { get; set; }
    }
}