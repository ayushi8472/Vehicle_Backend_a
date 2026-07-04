using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VehicleService.API.Data;
using VehicleService.API.DTOs;
using VehicleService.API.Models;

namespace VehicleService.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class BookingController : ControllerBase
{
    private readonly AppDbContext _context;

    public BookingController(AppDbContext context)
    {
        _context = context;
    }

    // CREATE BOOKING
    [HttpPost("create")]
    public IActionResult CreateBooking(CreateBookingDto dto)
    {
        try
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            if (dto.BookingDate.Date < DateTime.UtcNow.Date)
            {
                return BadRequest(new
                {
                    message =
                        "Booking date cannot be in the past."
                });
            }

            if (string.IsNullOrWhiteSpace(dto.TimeSlot))
            {
                return BadRequest(new
                {
                    message =
                        "Time slot is required."
                });
            }

            if (string.IsNullOrWhiteSpace(dto.PickupAddress))
            {
                return BadRequest(new
                {
                    message =
                        "Pickup address is required."
                });
            }

            var userId =
                User.Claims.FirstOrDefault(
                    x => x.Type == "UserId")?.Value;

            if (userId == null)
            {
                return Unauthorized();
            }

            int loggedInUserId =
                Convert.ToInt32(userId);

            var vehicle =
                _context.Vehicles
                .FirstOrDefault(x =>
                    x.Id == dto.VehicleId &&
                    x.UserId == loggedInUserId);

            if (vehicle == null)
            {
                return BadRequest(new
                {
                    message = "Vehicle not found."
                });
            }

            var service =
                _context.ServiceCategories
                .FirstOrDefault(x =>
                    x.Id == dto.ServiceCategoryId &&
                    x.IsActive);

            if (service == null)
            {
                return BadRequest(new
                {
                    message =
                        "Service category not found."
                });
            }

            var duplicateBooking =
                _context.ServiceRequests
                .FirstOrDefault(x =>
                    x.VehicleId == dto.VehicleId &&
                    x.BookingDate.Date ==
                        dto.BookingDate.Date &&
                    x.TimeSlot ==
                        dto.TimeSlot &&
                    x.Status != "Cancelled");

            if (duplicateBooking != null)
            {
                return BadRequest(new
                {
                    message =
                        "A booking already exists for this vehicle, date and time slot."
                });
            }

            var bookingNumber =
                "BK" +
                DateTime.UtcNow.Ticks
                .ToString()
                .Substring(10);

            var booking =
                new ServiceRequest
                {
                    BookingNumber =
                        bookingNumber,
                    UserId =
                        loggedInUserId,
                    VehicleId =
                        dto.VehicleId,
                    ServiceCategoryId =
                        dto.ServiceCategoryId,
                    BookingDate =
                        dto.BookingDate,
                    TimeSlot =
                        dto.TimeSlot.Trim(),
                    PickupAddress =
                        dto.PickupAddress.Trim(),
                    Status = "Pending",
                    PaymentStatus = "Pending",
                    TotalAmount =
                        service.Price,
                    CreatedDate =
                        DateTime.UtcNow
                };

            _context.ServiceRequests
                .Add(booking);

            _context.SaveChanges();

            var history =
                new BookingStatusHistory
                {
                    BookingId =
                        booking.Id,
                    Status = "Pending",
                    Remarks =
                        "Booking Created",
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
                    "Booking Created Successfully",
                bookingId =
                    booking.Id,
                bookingNumber =
                    booking.BookingNumber,
                amount =
                    booking.TotalAmount
            });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new
            {
                success = false,
                message =
                    "Error while creating booking.",
                error = ex.Message
            });
        }
    }

    // GET MY BOOKINGS
    [HttpGet("my-bookings")]
    public IActionResult MyBookings()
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

            var bookings =
                _context.ServiceRequests
                .Include(x => x.Vehicle)
                .Include(x => x.ServiceCategory)
                .Where(x =>
                    x.UserId ==
                    Convert.ToInt32(userId))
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

    // GET BOOKING DETAILS
    [HttpGet("details/{id}")]
    public IActionResult BookingDetails(int id)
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

            var booking =
                _context.ServiceRequests
                .Include(x => x.Vehicle)
                .Include(x => x.ServiceCategory)
                .Include(x => x.Partner)
                .FirstOrDefault(x =>
                    x.Id == id &&
                    x.UserId ==
                    Convert.ToInt32(userId));

            if (booking == null)
            {
                return NotFound(new
                {
                    message =
                        "Booking not found."
                });
            }

            return Ok(booking);
        }
        catch (Exception ex)
        {
            return StatusCode(500, new
            {
                message =
                    "Error while fetching booking details.",
                error = ex.Message
            });
        }
    }

    // CANCEL BOOKING
    [HttpPut("cancel/{id}")]
    public IActionResult CancelBooking(int id)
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

            var booking =
                _context.ServiceRequests
                .FirstOrDefault(x =>
                    x.Id == id &&
                    x.UserId ==
                    Convert.ToInt32(userId));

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
                        "Completed booking cannot be cancelled."
                });
            }

            if (booking.Status == "Cancelled")
            {
                return BadRequest(new
                {
                    message =
                        "Booking is already cancelled."
                });
            }

            booking.Status = "Cancelled";

            _context.SaveChanges();

            var history =
                new BookingStatusHistory
                {
                    BookingId =
                        booking.Id,
                    Status =
                        "Cancelled",
                    Remarks =
                        "Booking Cancelled By Customer",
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
                    "Booking Cancelled Successfully"
            });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new
            {
                success = false,
                message =
                    "Error while cancelling booking.",
                error = ex.Message
            });
        }
    }

    // BOOKING STATUS HISTORY
    [HttpGet("history/{bookingId}")]
    public IActionResult BookingHistory(
        int bookingId)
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

            var booking =
                _context.ServiceRequests
                .FirstOrDefault(x =>
                    x.Id == bookingId &&
                    x.UserId ==
                    Convert.ToInt32(userId));

            if (booking == null)
            {
                return NotFound(new
                {
                    message =
                        "Booking not found."
                });
            }

            var history =
                _context.BookingStatusHistories
                .Where(x =>
                    x.BookingId ==
                    bookingId)
                .OrderBy(x =>
                    x.UpdatedDate)
                .ToList();

            return Ok(history);
        }
        catch (Exception ex)
        {
            return StatusCode(500, new
            {
                message =
                    "Error while fetching booking history.",
                error = ex.Message
            });
        }
    }
}