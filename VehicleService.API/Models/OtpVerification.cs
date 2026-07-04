namespace VehicleService.API.Models
{
    public class OtpVerification
    {
        public int Id { get; set; }

        public string Phone { get; set; }

        public string Otp { get; set; }

        public DateTime ExpiryTime { get; set; }

        public bool IsVerified { get; set; }
    }
}
