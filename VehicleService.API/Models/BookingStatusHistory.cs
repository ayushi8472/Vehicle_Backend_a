namespace VehicleService.API.Models
{
    public class BookingStatusHistory
    {
        public int Id { get; set; }

        public int BookingId { get; set; }

        public string Status { get; set; }

        public string? Remarks { get; set; }

        public DateTime UpdatedDate { get; set; }
            = DateTime.UtcNow;

        // NAVIGATION
        public ServiceRequest ServiceRequest
        { get; set; }
    }
}
