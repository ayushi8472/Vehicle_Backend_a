using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using VehicleService.API.Data;
using VehicleService.API.DTOs;
using VehicleService.API.Helpers;
using VehicleService.API.Models;

namespace VehicleService.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
[AdminAuthorize]
public class AdminController : ControllerBase
{
    private readonly AppDbContext _context;

    public AdminController(
        AppDbContext context)
    {
        _context = context;
    }

    // DASHBOARD STATS
    [HttpGet("dashboard-stats")]
    public IActionResult DashboardStats()
    {
        try
        {
            var totalUsers =
                _context.Users.Count();

            var totalPartners =
                _context.Partners.Count();

            var totalBookings =
                _context.ServiceRequests.Count();

            var pendingBookings =
                _context.ServiceRequests
                    .Count(x =>
                        x.Status == "Pending");

            var completedBookings =
                _context.ServiceRequests
                    .Count(x =>
                        x.Status == "Completed");

            return Ok(new
            {
                totalUsers,
                totalPartners,
                totalBookings,
                pendingBookings,
                completedBookings
            });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new
            {
                message =
                    "Error while loading dashboard.",
                error = ex.Message
            });
        }
    }

    // GET ALL USERS
    [HttpGet("users")]
    public IActionResult GetUsers()
    {
        try
        {
            var users =
                _context.Users
                .OrderByDescending(
                    x => x.CreatedDate)
                .ToList();

            return Ok(users);
        }
        catch (Exception ex)
        {
            return StatusCode(500, new
            {
                message =
                    "Error while fetching users.",
                error = ex.Message
            });
        }
    }

    // GET ALL PARTNERS
    [HttpGet("partners")]
    public IActionResult GetPartners()
    {
        try
        {
            var partners =
                _context.Partners
                .OrderByDescending(
                    x => x.Id)
                .ToList();

            return Ok(partners);
        }
        catch (Exception ex)
        {
            return StatusCode(500, new
            {
                message =
                    "Error while fetching partners.",
                error = ex.Message
            });
        }
    }

    // APPROVE PARTNER
    [HttpPut("approve-partner/{id}")]
    public IActionResult ApprovePartner(int id)
    {
        try
        {
            var partner =
                _context.Partners
                .FirstOrDefault(x =>
                    x.Id == id);

            if (partner == null)
            {
                return NotFound(new
                {
                    message =
                        "Partner not found."
                });
            }

            if (partner.IsApproved)
            {
                return BadRequest(new
                {
                    message =
                        "Partner is already approved."
                });
            }

            partner.IsApproved = true;

            var user =
                _context.Users
                .FirstOrDefault(x =>
                    x.Id == partner.UserId);

            if (user != null)
            {
                user.Role = "Partner";
            }

            _context.SaveChanges();

            return Ok(new
            {
                success = true,
                message =
                    "Partner Approved Successfully"
            });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new
            {
                success = false,
                message =
                    "Error while approving partner.",
                error = ex.Message
            });
        }
    }

    // GET ALL BOOKINGS
    [HttpGet("bookings")]
    public IActionResult GetBookings()
    {
        try
        {
            var bookings =
                _context.ServiceRequests
                .OrderByDescending(
                    x => x.CreatedDate)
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

    // ASSIGN BOOKING TO PARTNER
    [HttpPut("assign-booking")]
    public IActionResult AssignBooking(
        AssignBookingToPartnerDto dto)
    {
        try
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var booking =
                _context.ServiceRequests
                .FirstOrDefault(x =>
                    x.Id == dto.BookingId);

            if (booking == null)
            {
                return NotFound(new
                {
                    message =
                        "Booking not found."
                });
            }

            var partner =
                _context.Partners
                .FirstOrDefault(x =>
                    x.Id == dto.PartnerId);

            if (partner == null)
            {
                return NotFound(new
                {
                    message =
                        "Partner not found."
                });
            }

            if (!partner.IsApproved)
            {
                return BadRequest(new
                {
                    message =
                        "Partner is not approved."
                });
            }

            booking.PartnerId =
                dto.PartnerId;

            booking.Status =
                "PartnerAssigned";

            _context.SaveChanges();

            var history =
                new BookingStatusHistory
                {
                    BookingId =
                        booking.Id,
                    Status =
                        "PartnerAssigned",
                    Remarks =
                        "Partner Assigned By Admin",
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
                    "Booking Assigned Successfully"
            });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new
            {
                success = false,
                message =
                    "Error while assigning booking.",
                error = ex.Message
            });
        }
    }
}