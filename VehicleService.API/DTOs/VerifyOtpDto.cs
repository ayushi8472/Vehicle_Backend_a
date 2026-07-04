using System.ComponentModel.DataAnnotations;

namespace VehicleService.API.DTOs
{
    public class VerifyOtpDto
    {
        [Required(ErrorMessage = "Mobile number is required")]
        [RegularExpression(
            @"^[6-9]\d{9}$",
            ErrorMessage = "Please enter a valid 10 digit mobile number")]
        public string Phone { get; set; }

        [Required(ErrorMessage = "OTP is required")]
        [StringLength(
            6,
            MinimumLength = 4,
            ErrorMessage = "OTP must be between 4 and 6 digits")]
        public string Otp { get; set; }
    }
}