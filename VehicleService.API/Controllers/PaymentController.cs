using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using VehicleService.API.Data;
using VehicleService.API.DTOs;
using VehicleService.API.Models;

namespace VehicleService.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class PaymentController : ControllerBase
{
    private readonly AppDbContext _context;

    public PaymentController(
        AppDbContext context)
    {
        _context = context;
    }

    // CREATE PAYMENT ORDER
    [HttpPost("create-order")]
    public IActionResult CreateOrder(
        CreatePaymentOrderDto dto)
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

            var booking =
                _context.ServiceRequests
                .FirstOrDefault(x =>
                    x.Id == dto.BookingId &&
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

            if (booking.PaymentStatus == "Paid")
            {
                return BadRequest(new
                {
                    message =
                        "Payment already completed."
                });
            }

            return Ok(new
            {
                success = true,
                bookingId = booking.Id,
                bookingNumber =
                    booking.BookingNumber,
                amount =
                    booking.TotalAmount,
                paymentStatus =
                    booking.PaymentStatus
            });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new
            {
                success = false,
                message =
                    "Error while creating payment order.",
                error = ex.Message
            });
        }
    }

    // VERIFY PAYMENT
    [HttpPost("verify-payment")]
    public IActionResult VerifyPayment(
        VerifyPaymentDto dto)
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

            var booking =
                _context.ServiceRequests
                .FirstOrDefault(x =>
                    x.Id == dto.BookingId &&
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

            if (booking.PaymentStatus == "Paid")
            {
                return BadRequest(new
                {
                    message =
                        "Payment already completed."
                });
            }

            var existingPayment =
                _context.Payments
                .FirstOrDefault(x =>
                    x.PaymentId ==
                    dto.PaymentId);

            if (existingPayment != null)
            {
                return BadRequest(new
                {
                    message =
                        "Duplicate payment detected."
                });
            }

            var payment =
                new Payment
                {
                    BookingId =
                        booking.Id,

                    PaymentId =
                        dto.PaymentId.Trim(),

                    Amount =
                        booking.TotalAmount,

                    PaymentMethod =
                        dto.PaymentMethod.Trim(),

                    PaymentStatus =
                        "Success",

                    PaidDate =
                        DateTime.UtcNow
                };

            _context.Payments.Add(payment);

            booking.PaymentStatus = "Paid";

            _context.SaveChanges();

            return Ok(new
            {
                success = true,
                message =
                    "Payment Successful"
            });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new
            {
                success = false,
                message =
                    "Error while processing payment.",
                error = ex.Message
            });
        }
    }

    // GET BOOKING PAYMENTS
    [HttpGet("booking-payments/{bookingId}")]
    public IActionResult BookingPayments(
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

            var payments =
                _context.Payments
                .Where(x =>
                    x.BookingId ==
                    bookingId)
                .OrderByDescending(x =>
                    x.PaidDate)
                .ToList();

            return Ok(payments);
        }
        catch (Exception ex)
        {
            return StatusCode(500, new
            {
                message =
                    "Error while fetching payments.",
                error = ex.Message
            });
        }
    }
}