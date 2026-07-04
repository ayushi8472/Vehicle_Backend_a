namespace VehicleService.API.Models
{
    public class Review
    {
        public int Id { get; set; }

        public int BookingId { get; set; }

        public int UserId { get; set; }

        public int Rating { get; set; }

        public string? ReviewText { get; set; }

        public DateTime CreatedDate { get; set; }
            = DateTime.UtcNow;

        // Navigation Properties
        public ServiceRequest ServiceRequest { get; set; }

        public User User { get; set; }
    }
}
