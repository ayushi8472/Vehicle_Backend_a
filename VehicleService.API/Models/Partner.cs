namespace VehicleService.API.Models
{
    public class Partner
    {
        public int Id { get; set; }

        public int UserId { get; set; }

        public string ShopName { get; set; }

        public string OwnerName { get; set; }

        public string Phone { get; set; }

        public string Address { get; set; }

        public string City { get; set; }

        public decimal Latitude { get; set; }

        public decimal Longitude { get; set; }

        public bool IsApproved { get; set; }

        public decimal Rating { get; set; }

        // NAVIGATION
        public User User { get; set; }

        public ICollection<ServiceRequest> ServiceRequests
        { get; set; }
    }
}
