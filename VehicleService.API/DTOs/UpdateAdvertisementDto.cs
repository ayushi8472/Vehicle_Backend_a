using System.ComponentModel.DataAnnotations;

namespace VehicleService.API.DTOs
{
    public class UpdateAdvertisementDto
    {
        [Required(ErrorMessage = "Advertisement Id is required")]
        [Range(1, int.MaxValue,
            ErrorMessage = "Invalid Advertisement Id")]
        public int Id { get; set; }

        [Required(ErrorMessage = "Title is required")]
        [StringLength(100,
            MinimumLength = 3,
            ErrorMessage = "Title must be between 3 and 100 characters")]
        public string Title { get; set; }

        [Required(ErrorMessage = "Description is required")]
        [StringLength(500,
            MinimumLength = 10,
            ErrorMessage = "Description must be between 10 and 500 characters")]
        public string Description { get; set; }

        [Required(ErrorMessage = "Image URL is required")]
        [Url(ErrorMessage = "Please enter a valid image URL")]
        public string ImageUrl { get; set; }

        [Url(ErrorMessage = "Please enter a valid redirect URL")]
        public string? RedirectUrl { get; set; }

        [Required(ErrorMessage = "Start date is required")]
        public DateTime StartDate { get; set; }

        [Required(ErrorMessage = "End date is required")]
        public DateTime EndDate { get; set; }

        public bool IsActive { get; set; }
    }
}