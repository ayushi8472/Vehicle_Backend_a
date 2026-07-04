namespace VehicleService.API.DTOs
{
    public class BookingDto
    {
        public int Id { get; set; }

        public string BookingNumber { get; set; }

        public DateTime BookingDate { get; set; }

        public string TimeSlot { get; set; }

        public string Status { get; set; }

        public decimal TotalAmount { get; set; }

        public string PaymentStatus { get; set; }

        public string VehicleNumber { get; set; }

        public string ServiceName { get; set; }

        public string PartnerName { get; set; }
    }
}
