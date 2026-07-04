using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using VehicleService.API.Data;
using VehicleService.API.DTOs;
using VehicleService.API.Helpers;
using VehicleService.API.Models;

namespace VehicleService.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AdvertisementController : ControllerBase
{
    private readonly AppDbContext _context;

    public AdvertisementController(AppDbContext context)
    {
        _context = context;
    }

    // ADD ADVERTISEMENT
    [Authorize]
    [AdminAuthorize]
    [HttpPost("add")]
    public IActionResult AddAdvertisement(
        AddAdvertisementDto dto)
    {
        try
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            if (dto.EndDate <= dto.StartDate)
            {
                return BadRequest(new
                {
                    message =
                        "End date must be greater than start date."
                });
            }

            if (dto.StartDate.Date < DateTime.UtcNow.Date)
            {
                return BadRequest(new
                {
                    message =
                        "Start date cannot be in the past."
                });
            }

            var duplicateAdvertisement =
                _context.Advertisements
                .FirstOrDefault(x =>
                    x.Title.ToLower().Trim() ==
                    dto.Title.ToLower().Trim());

            if (duplicateAdvertisement != null)
            {
                return BadRequest(new
                {
                    message =
                        "Advertisement with same title already exists."
                });
            }

            var advertisement =
                new Advertisement
                {
                    Title =
                        dto.Title.Trim(),

                    Description =
                        dto.Description.Trim(),

                    ImageUrl =
                        dto.ImageUrl.Trim(),

                    RedirectUrl =
                        dto.RedirectUrl?.Trim(),

                    StartDate =
                        dto.StartDate,

                    EndDate =
                        dto.EndDate,

                    IsActive = true,

                    CreatedDate =
                        DateTime.UtcNow
                };

            _context.Advertisements.Add(
                advertisement);

            _context.SaveChanges();

            return Ok(new
            {
                success = true,
                message =
                    "Advertisement Added Successfully",
                advertisementId =
                    advertisement.Id
            });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new
            {
                success = false,
                message =
                    "Error while adding advertisement.",
                error = ex.Message
            });
        }
    }

    // GET ACTIVE ADS
    [HttpGet("active")]
    public IActionResult ActiveAdvertisements()
    {
        try
        {
            var today =
                DateTime.UtcNow.Date;

            var advertisements =
                _context.Advertisements
                .Where(x =>
                    x.IsActive &&
                    x.StartDate.Date <= today &&
                    x.EndDate.Date >= today)
                .OrderByDescending(x =>
                    x.CreatedDate)
                .ToList();

            return Ok(advertisements);
        }
        catch (Exception ex)
        {
            return StatusCode(500, new
            {
                success = false,
                message =
                    "Error while fetching advertisements.",
                error = ex.Message
            });
        }
    }

    // GET ALL ADS
    [Authorize]
    [AdminAuthorize]
    [HttpGet("all")]
    public IActionResult AllAdvertisements()
    {
        try
        {
            var advertisements =
                _context.Advertisements
                .OrderByDescending(x =>
                    x.CreatedDate)
                .ToList();

            return Ok(advertisements);
        }
        catch (Exception ex)
        {
            return StatusCode(500, new
            {
                success = false,
                message =
                    "Error while fetching advertisements.",
                error = ex.Message
            });
        }
    }

    // GET ADVERTISEMENT BY ID
    [Authorize]
    [AdminAuthorize]
    [HttpGet("{id}")]
    public IActionResult GetAdvertisement(
        int id)
    {
        try
        {
            var advertisement =
                _context.Advertisements
                .FirstOrDefault(x =>
                    x.Id == id);

            if (advertisement == null)
            {
                return NotFound(new
                {
                    message =
                        "Advertisement not found."
                });
            }

            return Ok(advertisement);
        }
        catch (Exception ex)
        {
            return StatusCode(500, new
            {
                success = false,
                message =
                    "Error while fetching advertisement.",
                error = ex.Message
            });
        }
    }

    // UPDATE ADVERTISEMENT
    [Authorize]
    [AdminAuthorize]
    [HttpPut("update")]
    public IActionResult UpdateAdvertisement(
        UpdateAdvertisementDto dto)
    {
        try
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            if (dto.EndDate <= dto.StartDate)
            {
                return BadRequest(new
                {
                    message =
                        "End date must be greater than start date."
                });
            }

            var advertisement =
                _context.Advertisements
                .FirstOrDefault(x =>
                    x.Id == dto.Id);

            if (advertisement == null)
            {
                return NotFound(new
                {
                    message =
                        "Advertisement not found."
                });
            }

            var duplicateAdvertisement =
                _context.Advertisements
                .FirstOrDefault(x =>
                    x.Id != dto.Id &&
                    x.Title.ToLower().Trim() ==
                    dto.Title.ToLower().Trim());

            if (duplicateAdvertisement != null)
            {
                return BadRequest(new
                {
                    message =
                        "Advertisement title already exists."
                });
            }

            advertisement.Title =
                dto.Title.Trim();

            advertisement.Description =
                dto.Description.Trim();

            advertisement.ImageUrl =
                dto.ImageUrl.Trim();

            advertisement.RedirectUrl =
                dto.RedirectUrl?.Trim();

            advertisement.StartDate =
                dto.StartDate;

            advertisement.EndDate =
                dto.EndDate;

            advertisement.IsActive =
                dto.IsActive;

            advertisement.UpdatedDate =
                DateTime.UtcNow;

            _context.SaveChanges();

            return Ok(new
            {
                success = true,
                message =
                    "Advertisement Updated Successfully"
            });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new
            {
                success = false,
                message =
                    "Error while updating advertisement.",
                error = ex.Message
            });
        }
    }

    // DELETE ADVERTISEMENT
    [Authorize]
    [AdminAuthorize]
    [HttpDelete("delete/{id}")]
    public IActionResult DeleteAdvertisement(
        int id)
    {
        try
        {
            var advertisement =
                _context.Advertisements
                .FirstOrDefault(x =>
                    x.Id == id);

            if (advertisement == null)
            {
                return NotFound(new
                {
                    message =
                        "Advertisement not found."
                });
            }

            _context.Advertisements.Remove(
                advertisement);

            _context.SaveChanges();

            return Ok(new
            {
                success = true,
                message =
                    "Advertisement Deleted Successfully"
            });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new
            {
                success = false,
                message =
                    "Error while deleting advertisement.",
                error = ex.Message
            });
        }
    }
}