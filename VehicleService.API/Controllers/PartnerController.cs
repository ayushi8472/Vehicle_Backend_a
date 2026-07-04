using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using VehicleService.API.Data;
using VehicleService.API.DTOs;
using VehicleService.API.Models;

namespace VehicleService.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class PartnerController : ControllerBase
{
    private readonly AppDbContext _context;

    public PartnerController(
        AppDbContext context)
    {
        _context = context;
    }

    // REGISTER PARTNER
    [HttpPost("register")]
    public IActionResult RegisterPartner(
        RegisterPartnerDto dto)
    {
        try
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var userId =
                User.Claims.FirstOrDefault(
                    x => x.Type == "UserId")?.Value;

            if (userId == null)
            {
                return Unauthorized();
            }

            var existingPartner =
                _context.Partners
                .FirstOrDefault(x =>
                    x.UserId ==
                    Convert.ToInt32(userId));

            if (existingPartner != null)
            {
                return BadRequest(new
                {
                    message =
                        "Partner already exists."
                });
            }

            var existingPhone =
                _context.Partners
                .FirstOrDefault(x =>
                    x.Phone ==
                    dto.Phone.Trim());

            if (existingPhone != null)
            {
                return BadRequest(new
                {
                    message =
                        "Phone number already registered."
                });
            }

            var partner =
                new Partner
                {
                    UserId =
                        Convert.ToInt32(userId),

                    ShopName =
                        dto.ShopName.Trim(),

                    OwnerName =
                        dto.OwnerName.Trim(),

                    Phone =
                        dto.Phone.Trim(),

                    Address =
                        dto.Address.Trim(),

                    City =
                        dto.City.Trim(),

                    Latitude =
                        dto.Latitude,

                    Longitude =
                        dto.Longitude,

                    IsApproved = false,

                    Rating = 0
                };

            _context.Partners.Add(partner);

            // DO NOT CHANGE ROLE HERE
            // Role will be updated after Admin approval

            _context.SaveChanges();

            return Ok(new
            {
                success = true,
                message =
                    "Partner Registration Submitted Successfully. Waiting for Admin Approval."
            });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new
            {
                success = false,
                message =
                    "Error while registering partner.",
                error = ex.Message
            });
        }
    }

    // GET PARTNER PROFILE
    [HttpGet("profile")]
    public IActionResult PartnerProfile()
    {
        try
        {
            var userId =
                User.Claims.FirstOrDefault(
                    x => x.Type == "UserId")?.Value;

            if (userId == null)
            {
                return Unauthorized();
            }

            var partner =
                _context.Partners
                .FirstOrDefault(x =>
                    x.UserId ==
                    Convert.ToInt32(userId));

            if (partner == null)
            {
                return NotFound(new
                {
                    message =
                        "Partner profile not found."
                });
            }

            return Ok(partner);
        }
        catch (Exception ex)
        {
            return StatusCode(500, new
            {
                message =
                    "Error while fetching profile.",
                error = ex.Message
            });
        }
    }

    // GET ASSIGNED BOOKINGS
    [HttpGet("assigned-bookings")]
    public IActionResult AssignedBookings()
    {
        try
        {
            var userId =
                User.Claims.FirstOrDefault(
                    x => x.Type == "UserId")?.Value;

            if (userId == null)
            {
                return Unauthorized();
            }

            var partner =
                _context.Partners
                .FirstOrDefault(x =>
                    x.UserId ==
                    Convert.ToInt32(userId));

            if (partner == null)
            {
                return NotFound(new
                {
                    message =
                        "Partner profile not found."
                });
            }

            if (!partner.IsApproved)
            {
                return BadRequest(new
                {
                    message =
                        "Partner account is not approved yet."
                });
            }

            var bookings =
                _context.ServiceRequests
                .Where(x =>
                    x.PartnerId ==
                    partner.Id)
                .OrderByDescending(x =>
                    x.CreatedDate)
                .ToList();

            return Ok(bookings);
        }
        catch (Exception ex)
        {
            return StatusCode(500, new
            {
                message =
                    "Error while fetching bookings.",
                error = ex.Message
            });
        }
    }

    // UPDATE BOOKING STATUS
    [HttpPut("update-booking-status")]
    public IActionResult UpdateBookingStatus(
        UpdatePartnerBookingStatusDto dto)
    {
        try
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var validStatuses =
                new[]
                {
                    "PartnerAssigned",
                    "InProgress",
                    "Completed",
                    "Cancelled"
                };

            if (!validStatuses.Contains(
                    dto.Status.Trim(),
                    StringComparer.OrdinalIgnoreCase))
            {
                return BadRequest(new
                {
                    message =
                        "Invalid booking status."
                });
            }

            var userId =
                User.Claims.FirstOrDefault(
                    x => x.Type == "UserId")?.Value;

            if (userId == null)
            {
                return Unauthorized();
            }

            var partner =
                _context.Partners
                .FirstOrDefault(x =>
                    x.UserId ==
                    Convert.ToInt32(userId));

            if (partner == null)
            {
                return NotFound(new
                {
                    message =
                        "Partner profile not found."
                });
            }

            if (!partner.IsApproved)
            {
                return BadRequest(new
                {
                    message =
                        "Partner account is not approved yet."
                });
            }

            var booking =
                _context.ServiceRequests
                .FirstOrDefault(x =>
                    x.Id ==
                    dto.BookingId &&
                    x.PartnerId ==
                    partner.Id);

            if (booking == null)
            {
                return NotFound(new
                {
                    message =
                        "Booking not found."
                });
            }

            if (booking.Status == "Completed")
            {
                return BadRequest(new
                {
                    message =
                        "Completed booking cannot be updated."
                });
            }

            if (booking.Status == "Cancelled")
            {
                return BadRequest(new
                {
                    message =
                        "Cancelled booking cannot be updated."
                });
            }

            booking.Status =
                dto.Status.Trim();

            _context.SaveChanges();

            var history =
                new BookingStatusHistory
                {
                    BookingId =
                        booking.Id,

                    Status =
                        dto.Status.Trim(),

                    Remarks =
                        dto.Remarks?.Trim(),

                    UpdatedDate =
                        DateTime.UtcNow
                };

            _context.BookingStatusHistories
                .Add(history);

            _context.SaveChanges();

            return Ok(new
            {
                success = true,
                message =
                    "Booking Status Updated Successfully"
            });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new
            {
                success = false,
                message =
                    "Error while updating booking status.",
                error = ex.Message
            });
        }
    }
}