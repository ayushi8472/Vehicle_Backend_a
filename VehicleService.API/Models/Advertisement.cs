namespace VehicleService.API.Models
{
    public class Advertisement
    {
        public int Id { get; set; }

        // Advertisement Title
        public string Title { get; set; }

        // Advertisement Description
        public string Description { get; set; }

        // Cloudinary / S3 / Public Image URL
        public string ImageUrl { get; set; }

        // Optional redirect link
        public string? RedirectUrl { get; set; }

        // Advertisement active period
        public DateTime StartDate { get; set; }

        public DateTime EndDate { get; set; }

        // Enable / Disable advertisement
        public bool IsActive { get; set; } = true;

        // Audit Fields
        public DateTime CreatedDate { get; set; }
            = DateTime.UtcNow;

        public DateTime? UpdatedDate { get; set; }
    }
}