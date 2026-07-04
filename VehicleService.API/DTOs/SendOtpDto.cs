using System.ComponentModel.DataAnnotations;

namespace VehicleService.API.DTOs
{
    public class SendOtpDto
    {
        [Required(ErrorMessage = "Mobile number is required")]
        [RegularExpression(
            @"^[6-9]\d{9}$",
            ErrorMessage = "Please enter a valid 10 digit mobile number")]
        public string Phone { get; set; }
    }
}