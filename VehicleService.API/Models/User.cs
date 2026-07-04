
namespace VehicleService.API.Models;

public class User
{
    public int Id { get; set; }

    public string Name { get; set; }

    public string Phone { get; set; }

    public string? Email { get; set; }

    public string Role { get; set; } = "Customer";

    public string? ProfileImage { get; set; }

    public string? Address { get; set; }

    public string? City { get; set; }

    public bool IsActive { get; set; } = true;

    public DateTime CreatedDate { get; set; }
        = DateTime.UtcNow;

    // NAVIGATION
    public ICollection<Vehicle> Vehicles { get; set; }
}

