using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VehicleService.API.Data;
using VehicleService.API.DTOs;

namespace VehicleService.API.Controllers;

[ApiController]
[Route("api/customer")]
public class CustomerDashboardController : ControllerBase
{
    private readonly AppDbContext _context;

    public CustomerDashboardController(
        AppDbContext context)
    {
        _context = context;
    }

    [HttpGet("dashboard/{userId}")]
    public async Task<IActionResult> GetDashboard(
        int userId)
    {
        var customer =
            await _context.Users
            .FirstOrDefaultAsync(x =>
                x.Id == userId);

        if (customer == null)
        {
            return NotFound(
                new
                {
                    message = "Customer not found"
                });
        }

        var response =
            new CustomerDashboardDto
            {
                Customer =
                    new CustomerDto
                    {
                        CustomerId = customer.Id,
                        Name = customer.Name,
                        MobileNumber = customer.Phone,
                        Email = customer.Email,
                        ProfileImageUrl =
                            customer.ProfileImage
                    },

                Advertisements =
                    await _context.Advertisements
                    .Where(x =>
                        x.IsActive &&
                        x.StartDate <= DateTime.UtcNow &&
                        x.EndDate >= DateTime.UtcNow)
                    .Select(x =>
                        new AddAdvertisementDto
                        {
                            Id = x.Id,
                            Title = x.Title,
                            Description =
                                x.Description,
                            ImageUrl =
                                x.ImageUrl,
                            RedirectUrl =
                                x.RedirectUrl
                        })
                    .ToListAsync(),

                Vehicles =
                    await _context.Vehicles
                    .Where(x =>
                        x.UserId == userId)
                    .Select(x =>
                        new AddVehicleDto
                        {
                            Id = x.Id,
                            VehicleNumber =
                                x.VehicleNumber,
                            Brand = x.Brand,
                            Model = x.Model,
                            FuelType =
                                x.FuelType,
                            VehicleType =
                                x.VehicleType
                        })
                    .ToListAsync(),

                Services =
                    await _context.ServiceCategories
                    .Where(x =>
                        x.IsActive)
                    .Select(x =>
                        new AddServiceCategoryDto
                        {
                            Id = x.Id,
                            Name =
                                x.Name,
                            Description =
                                x.Description,
                            Price =
                                x.Price
                        })
                    .ToListAsync(),

                Bookings =
                    await _context.ServiceRequests
                    .Where(x =>
                        x.UserId == userId)
                    .OrderByDescending(x =>
                        x.CreatedDate)
                    .Take(5)
                    .Select(x =>
                        new BookingDto
                        {
                            Id = x.Id,
                            BookingNumber =
                                x.BookingNumber,

                            BookingDate =
                                x.BookingDate,

                            TimeSlot =
                                x.TimeSlot,

                            Status =
                                x.Status,

                            TotalAmount =
                                x.TotalAmount,

                            PaymentStatus =
                                x.PaymentStatus,

                            VehicleNumber =
                                x.Vehicle.VehicleNumber,

                            ServiceName =
                                x.ServiceCategory.Name,

                            PartnerName =
                                x.Partner != null
                                    ? x.Partner.ShopName
                                    : "Not Assigned"
                        })
                    .ToListAsync()
            };

        return Ok(response);
    }
}