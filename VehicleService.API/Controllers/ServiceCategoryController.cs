using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using VehicleService.API.Data;
using VehicleService.API.DTOs;
using VehicleService.API.Helpers;
using VehicleService.API.Models;

namespace VehicleService.API.Controllers;


[ApiController]
[Route("api/[controller]")]
public class ServiceCategoryController : ControllerBase
{
    private readonly AppDbContext _context;

    public ServiceCategoryController(
        AppDbContext context)
    {
        _context = context;
    }

    // ADD SERVICE CATEGORY
    [Authorize]
    [AdminAuthorize]
    [HttpPost("add")]
    public IActionResult AddServiceCategory(
        AddServiceCategoryDto dto)
    {
        try
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var existingService =
                _context.ServiceCategories
                .FirstOrDefault(x =>
                    x.Name.ToLower().Trim() ==
                    dto.Name.ToLower().Trim());

            if (existingService != null)
            {
                return BadRequest(new
                {
                    message =
                        "Service category already exists."
                });
            }

            var service =
                new ServiceCategory
                {
                    Name =
                        dto.Name.Trim(),

                    Description =
                        dto.Description.Trim(),

                    Price =
                        dto.Price,

                    ImageUrl =
                        dto.ImageUrl?.Trim(),

                    IsActive = true
                };

            _context.ServiceCategories
                .Add(service);

            _context.SaveChanges();

            return Ok(new
            {
                success = true,
                message =
                    "Service Category Added Successfully"
            });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new
            {
                success = false,
                message =
                    "Error while adding service category.",
                error = ex.Message
            });
        }
    }

    // GET ACTIVE SERVICES
    [HttpGet("all")]
    public IActionResult GetAllServices()
    {
        try
        {
            var services =
                _context.ServiceCategories
                .Where(x => x.IsActive)
                .OrderBy(x => x.Name)
                .ToList();

            return Ok(services);
        }
        catch (Exception ex)
        {
            return StatusCode(500, new
            {
                message =
                    "Error while fetching services.",
                error = ex.Message
            });
        }
    }

    // GET ALL SERVICES FOR ADMIN
    [Authorize]
    [AdminAuthorize]
    [HttpGet("admin-all")]
    public IActionResult GetAllServicesAdmin()
    {
        try
        {
            var services =
                _context.ServiceCategories
                .OrderBy(x => x.Name)
                .ToList();

            return Ok(services);
        }
        catch (Exception ex)
        {
            return StatusCode(500, new
            {
                message =
                    "Error while fetching services.",
                error = ex.Message
            });
        }
    }

    // UPDATE SERVICE CATEGORY
    [Authorize]
    [AdminAuthorize]
    [HttpPut("update")]
    public IActionResult UpdateServiceCategory(
        UpdateServiceCategoryDto dto)
    {
        try
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var service =
                _context.ServiceCategories
                .FirstOrDefault(x =>
                    x.Id == dto.Id);

            if (service == null)
            {
                return NotFound(new
                {
                    message =
                        "Service category not found."
                });
            }

            var duplicateService =
                _context.ServiceCategories
                .FirstOrDefault(x =>
                    x.Id != dto.Id &&
                    x.Name.ToLower().Trim() ==
                    dto.Name.ToLower().Trim());

            if (duplicateService != null)
            {
                return BadRequest(new
                {
                    message =
                        "Service category already exists."
                });
            }

            service.Name =
                dto.Name.Trim();

            service.Description =
                dto.Description.Trim();

            service.Price =
                dto.Price;

            service.ImageUrl =
                dto.ImageUrl?.Trim();

            service.IsActive =
                dto.IsActive;

            _context.SaveChanges();

            return Ok(new
            {
                success = true,
                message =
                    "Service Category Updated Successfully"
            });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new
            {
                success = false,
                message =
                    "Error while updating service category.",
                error = ex.Message
            });
        }
    }

    // DELETE SERVICE CATEGORY
    [Authorize]
    [AdminAuthorize]
    [HttpDelete("delete/{id}")]
    public IActionResult DeleteServiceCategory(
        int id)
    {
        try
        {
            var service =
                _context.ServiceCategories
                .FirstOrDefault(x =>
                    x.Id == id);

            if (service == null)
            {
                return NotFound(new
                {
                    message =
                        "Service category not found."
                });
            }

            var serviceInUse =
                _context.ServiceRequests
                .Any(x =>
                    x.ServiceCategoryId == id);

            if (serviceInUse)
            {
                return BadRequest(new
                {
                    message =
                        "Service category cannot be deleted because bookings exist."
                });
            }

            _context.ServiceCategories
                .Remove(service);

            _context.SaveChanges();

            return Ok(new
            {
                success = true,
                message =
                    "Service Category Deleted Successfully"
            });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new
            {
                success = false,
                message =
                    "Error while deleting service category.",
                error = ex.Message
            });
        }
    }
}