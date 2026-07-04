namespace VehicleService.API.Models
{
    public class ServiceRequest
    {
        public int Id { get; set; }

        public string BookingNumber { get; set; }

        public int UserId { get; set; }

        public int VehicleId { get; set; }

        public int? PartnerId { get; set; }

        public int ServiceCategoryId { get; set; }

        public DateTime BookingDate { get; set; }

        public string TimeSlot { get; set; }

        public string PickupAddress { get; set; }

        public string Status { get; set; }
            = "Pending";

        public decimal TotalAmount { get; set; }

        public string PaymentStatus { get; set; }
            = "Pending";

        public DateTime CreatedDate { get; set; }
            = DateTime.UtcNow;

        // NAVIGATION
        public User User { get; set; }

        public Vehicle Vehicle { get; set; }

        public Partner? Partner { get; set; }

        public ServiceCategory ServiceCategory { get; set; }

        public ICollection<BookingStatusHistory>
            BookingStatusHistories
        { get; set; }

        public ICollection<Payment> Payments
        { get; set; }

        public ICollection<Review> Reviews
        { get; set; }
    }
}
