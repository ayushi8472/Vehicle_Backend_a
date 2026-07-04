using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VehicleService.API.Data;
using VehicleService.API.DTOs;
using VehicleService.API.Helpers;
using VehicleService.API.Models;

namespace VehicleService.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class ReviewController : ControllerBase
{
    private readonly AppDbContext _context;

    public ReviewController(AppDbContext context)
    {
        _context = context;
    }

    // ADD REVIEW
    [HttpPost("add")]
    public IActionResult AddReview(AddReviewDto dto)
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
                .Include(x => x.Partner)
                .FirstOrDefault(x =>
                    x.Id == dto.BookingId &&
                    x.UserId ==
                    Convert.ToInt32(userId));

            if (booking == null)
            {
                return NotFound(new
                {
                    message = "Booking not found."
                });
            }

            if (booking.Status != "Completed")
            {
                return BadRequest(new
                {
                    message =
                        "Review can only be submitted after service completion."
                });
            }

            var existingReview =
                _context.Reviews
                .FirstOrDefault(x =>
                    x.BookingId ==
                    dto.BookingId);

            if (existingReview != null)
            {
                return BadRequest(new
                {
                    message =
                        "Review already submitted."
                });
            }

            var review =
                new Review
                {
                    BookingId =
                        dto.BookingId,

                    UserId =
                        Convert.ToInt32(userId),

                    Rating =
                        dto.Rating,

                    ReviewText =
                        dto.ReviewText?.Trim(),

                    CreatedDate =
                        DateTime.UtcNow
                };

            _context.Reviews.Add(review);

            _context.SaveChanges();

            // UPDATE PARTNER RATING
            if (booking.PartnerId.HasValue)
            {
                var partnerReviews =
                    _context.Reviews
                    .Include(x =>
                        x.ServiceRequest)
                    .Where(x =>
                        x.ServiceRequest.PartnerId ==
                        booking.PartnerId)
                    .ToList();

                if (partnerReviews.Any())
                {
                    var averageRating =
                        partnerReviews
                        .Average(x =>
                            x.Rating);

                    var partner =
                        _context.Partners
                        .FirstOrDefault(x =>
                            x.Id ==
                            booking.PartnerId);

                    if (partner != null)
                    {
                        partner.Rating =
                            Convert.ToDecimal(
                                Math.Round(
                                    averageRating,
                                    2));

                        _context.SaveChanges();
                    }
                }
            }

            return Ok(new
            {
                success = true,
                message =
                    "Review Submitted Successfully"
            });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new
            {
                success = false,
                message =
                    "Error while submitting review.",
                error = ex.Message
            });
        }
    }

    // GET MY REVIEWS
    [HttpGet("my-reviews")]
    public IActionResult MyReviews()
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

            var reviews =
                _context.Reviews
                .Where(x =>
                    x.UserId ==
                    Convert.ToInt32(userId))
                .OrderByDescending(x =>
                    x.CreatedDate)
                .ToList();

            return Ok(reviews);
        }
        catch (Exception ex)
        {
            return StatusCode(500, new
            {
                message =
                    "Error while fetching reviews.",
                error = ex.Message
            });
        }
    }

    // GET REVIEWS BY PARTNER
    [HttpGet("partner/{partnerId}")]
    public IActionResult PartnerReviews(
        int partnerId)
    {
        try
        {
            var reviews =
                _context.Reviews
                .Include(x => x.User)
                .Include(x => x.ServiceRequest)
                .Where(x =>
                    x.ServiceRequest.PartnerId ==
                    partnerId)
                .OrderByDescending(x =>
                    x.CreatedDate)
                .ToList();

            return Ok(reviews);
        }
        catch (Exception ex)
        {
            return StatusCode(500, new
            {
                message =
                    "Error while fetching partner reviews.",
                error = ex.Message
            });
        }
    }

    // GET ALL REVIEWS
    [HttpGet("all")]
    public IActionResult AllReviews()
    {
        try
        {
            var reviews =
                _context.Reviews
                .Include(x => x.User)
                .Include(x => x.ServiceRequest)
                .OrderByDescending(x =>
                    x.CreatedDate)
                .ToList();

            return Ok(reviews);
        }
        catch (Exception ex)
        {
            return StatusCode(500, new
            {
                message =
                    "Error while fetching reviews.",
                error = ex.Message
            });
        }
    }
}