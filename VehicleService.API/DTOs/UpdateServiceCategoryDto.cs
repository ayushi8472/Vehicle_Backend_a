using System.ComponentModel.DataAnnotations;

namespace VehicleService.API.DTOs
{
    public class UpdateServiceCategoryDto
    {
        [Required(ErrorMessage = "Service Id is required")]
        [Range(1, int.MaxValue)]
        public int Id { get; set; }

        [Required(ErrorMessage = "Service name is required")]
        [StringLength(100,
            MinimumLength = 3,
            ErrorMessage = "Service name must be between 3 and 100 characters")]
        public string Name { get; set; }

        [Required(ErrorMessage = "Description is required")]
        [StringLength(500,
            MinimumLength = 10,
            ErrorMessage = "Description must be between 10 and 500 characters")]
        public string Description { get; set; }

        [Required(ErrorMessage = "Price is required")]
        [Range(1, 100000,
            ErrorMessage = "Price must be greater than 0")]
        public decimal Price { get; set; }

        [Url(ErrorMessage = "Please enter a valid image URL")]
        public string? ImageUrl { get; set; }

        public bool IsActive { get; set; }
    }
}