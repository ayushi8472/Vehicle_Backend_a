namespace VehicleService.API.Models
{
    public class Payment
    {
        public int Id { get; set; }

        public int BookingId { get; set; }

        public string PaymentId { get; set; }

        public decimal Amount { get; set; }

        public string PaymentMethod { get; set; }

        public string PaymentStatus { get; set; }

        public DateTime PaidDate { get; set; }
            = DateTime.UtcNow;

        // NAVIGATION
        public ServiceRequest ServiceRequest
        { get; set; }
    }
}
