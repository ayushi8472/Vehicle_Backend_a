namespace VehicleService.API.Models
{
    public class Vehicle
    {
        public int Id { get; set; }

        public int UserId { get; set; }

        public string VehicleNumber { get; set; }

        public string Brand { get; set; }

        public string Model { get; set; }

        public string FuelType { get; set; }

        public string VehicleType { get; set; }

        public string RCNumber { get; set; }

        public DateTime CreatedDate { get; set; }
            = DateTime.UtcNow;

        // NAVIGATION
        public User User { get; set; }

        public ICollection<ServiceRequest> ServiceRequests
        { get; set; }
    }
}
