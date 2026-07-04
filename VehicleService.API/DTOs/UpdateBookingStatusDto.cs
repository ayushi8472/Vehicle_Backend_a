namespace VehicleService.API.DTOs
{
    public class UpdateBookingStatusDto
    {
        public int BookingId { get; set; }

        public string Status { get; set; }

        public string? Remarks { get; set; }
    }
}
