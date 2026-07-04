using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using VehicleService.API.Data;
using VehicleService.API.DTOs;
using VehicleService.API.Models;

namespace VehicleService.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class VehicleController : ControllerBase
{
    private readonly AppDbContext _context;

    public VehicleController(AppDbContext context)
    {
        _context = context;
    }

    // ADD VEHICLE
    [HttpPost("add")]
    public IActionResult AddVehicle(AddVehicleDto dto)
    {
        try
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var userId = User.Claims
                .FirstOrDefault(x => x.Type == "UserId")
                ?.Value;

            if (userId == null)
            {
                return Unauthorized();
            }

            var vehicleNumber =
                dto.VehicleNumber.Trim().ToUpper();

            var existingVehicle =
                _context.Vehicles
                .FirstOrDefault(x =>
                    x.VehicleNumber.ToUpper() ==
                    vehicleNumber);

            if (existingVehicle != null)
            {
                return BadRequest(new
                {
                    message = "Vehicle already registered."
                });
            }

            var validFuelTypes = new[]
            {
                "Petrol",
                "Diesel",
                "Electric",
                "CNG",
                "Hybrid"
            };

            if (!validFuelTypes.Contains(dto.FuelType))
            {
                return BadRequest(new
                {
                    message = "Invalid fuel type."
                });
            }

            var validVehicleTypes = new[]
            {
                "Car",
                "Bike",
                "Scooter",
                "Truck"
            };

            if (!validVehicleTypes.Contains(dto.VehicleType))
            {
                return BadRequest(new
                {
                    message = "Invalid vehicle type."
                });
            }

            var vehicle = new Vehicle
            {
                UserId = Convert.ToInt32(userId),
                VehicleNumber = vehicleNumber,
                Brand = dto.Brand.Trim(),
                Model = dto.Model.Trim(),
                FuelType = dto.FuelType.Trim(),
                VehicleType = dto.VehicleType.Trim(),
                RCNumber = dto.RCNumber.Trim()
            };

            _context.Vehicles.Add(vehicle);

            _context.SaveChanges();

            return Ok(new
            {
                success = true,
                message = "Vehicle Added Successfully"
            });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new
            {
                success = false,
                message = "Error while adding vehicle.",
                error = ex.Message
            });
        }
    }

    // GET MY VEHICLES
    [HttpGet("my-vehicles")]
    public IActionResult MyVehicles()
    {
        try
        {
            var userId = User.Claims
                .FirstOrDefault(x => x.Type == "UserId")
                ?.Value;

            if (userId == null)
            {
                return Unauthorized();
            }

            var vehicles =
                _context.Vehicles
                .Where(x =>
                    x.UserId ==
                    Convert.ToInt32(userId))
                .OrderByDescending(x => x.Id)
                .ToList();

            return Ok(vehicles);
        }
        catch (Exception ex)
        {
            return StatusCode(500, new
            {
                success = false,
                message = "Error while fetching vehicles.",
                error = ex.Message
            });
        }
    }

    // UPDATE VEHICLE
    [HttpPut("update")]
    public IActionResult UpdateVehicle(
        UpdateVehicleDto dto)
    {
        try
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var userId = User.Claims
                .FirstOrDefault(x => x.Type == "UserId")
                ?.Value;

            if (userId == null)
            {
                return Unauthorized();
            }

            var validFuelTypes = new[]
            {
                "Petrol",
                "Diesel",
                "Electric",
                "CNG",
                "Hybrid"
            };

            if (!validFuelTypes.Contains(dto.FuelType))
            {
                return BadRequest(new
                {
                    message = "Invalid fuel type."
                });
            }

            var validVehicleTypes = new[]
            {
                "Car",
                "Bike",
                "Scooter",
                "Truck"
            };

            if (!validVehicleTypes.Contains(dto.VehicleType))
            {
                return BadRequest(new
                {
                    message = "Invalid vehicle type."
                });
            }

            var duplicateVehicle =
                _context.Vehicles
                .FirstOrDefault(x =>
                    x.Id != dto.Id &&
                    x.VehicleNumber.ToUpper().Trim() ==
                    dto.VehicleNumber.ToUpper().Trim());

            if (duplicateVehicle != null)
            {
                return BadRequest(new
                {
                    message =
                        "Vehicle number already exists."
                });
            }

            var vehicle =
                _context.Vehicles
                .FirstOrDefault(x =>
                    x.Id == dto.Id &&
                    x.UserId ==
                    Convert.ToInt32(userId));

            if (vehicle == null)
            {
                return NotFound(new
                {
                    message = "Vehicle not found."
                });
            }

            vehicle.VehicleNumber =
                dto.VehicleNumber.Trim().ToUpper();

            vehicle.Brand =
                dto.Brand.Trim();

            vehicle.Model =
                dto.Model.Trim();

            vehicle.FuelType =
                dto.FuelType.Trim();

            vehicle.VehicleType =
                dto.VehicleType.Trim();

            vehicle.RCNumber =
                dto.RCNumber.Trim();

            _context.SaveChanges();

            return Ok(new
            {
                success = true,
                message =
                    "Vehicle Updated Successfully"
            });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new
            {
                success = false,
                message =
                    "Error while updating vehicle.",
                error = ex.Message
            });
        }
    }

    // DELETE VEHICLE
    [HttpDelete("delete/{id}")]
    public IActionResult DeleteVehicle(int id)
    {
        try
        {
            var userId = User.Claims
                .FirstOrDefault(x => x.Type == "UserId")
                ?.Value;

            if (userId == null)
            {
                return Unauthorized();
            }

            var vehicle =
                _context.Vehicles
                .FirstOrDefault(x =>
                    x.Id == id &&
                    x.UserId ==
                    Convert.ToInt32(userId));

            if (vehicle == null)
            {
                return NotFound(new
                {
                    message = "Vehicle not found."
                });
            }

            var activeBooking =
                _context.ServiceRequests
                .Any(x =>
                    x.VehicleId == id &&
                    x.Status != "Cancelled");

            if (activeBooking)
            {
                return BadRequest(new
                {
                    message =
                        "Vehicle cannot be deleted because bookings exist."
                });
            }

            _context.Vehicles.Remove(vehicle);

            _context.SaveChanges();

            return Ok(new
            {
                success = true,
                message =
                    "Vehicle Deleted Successfully"
            });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new
            {
                success = false,
                message =
                    "Error while deleting vehicle.",
                error = ex.Message
            });
        }
    }

    [HttpGet("debug-token")]
    [AllowAnonymous]
    [HttpGet("test-token")]
    public IActionResult TestToken()
    {
        return Ok(new
        {
            IsAuthenticated = User.Identity?.IsAuthenticated,
            Claims = User.Claims.Select(x => new
            {
                x.Type,
                x.Value
            }).ToList()
        });
    }
}