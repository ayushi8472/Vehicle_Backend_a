using Microsoft.AspNetCore.Mvc;
using VehicleService.API.Data;
using VehicleService.API.DTOs;
using VehicleService.API.Helpers;
using VehicleService.API.Models;

namespace VehicleService.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly AppDbContext _context;
    private readonly JwtHelper _jwtHelper;

    public AuthController(AppDbContext context)
    {
        _context = context;
        _jwtHelper = new JwtHelper();
    }

    // SEND OTP
    [HttpPost("send-otp")]
    public IActionResult SendOtp(SendOtpDto dto)
    {
        try
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            dto.Phone = dto.Phone.Trim();

            // Prevent OTP spam (1 OTP every 30 seconds)
            var recentOtp =
                _context.OtpVerifications
                .Where(x => x.Phone == dto.Phone)
                .OrderByDescending(x => x.Id)
                .FirstOrDefault();

            if (recentOtp != null &&
                recentOtp.ExpiryTime >
                DateTime.UtcNow.AddMinutes(-4))
            {
                return BadRequest(new
                {
                    message =
                        "OTP already sent. Please wait before requesting another OTP."
                });
            }

            var otp =
                new Random()
                .Next(1000, 9999)
                .ToString();

            var otpEntry =
                new OtpVerification
                {
                    Phone = dto.Phone,
                    Otp = otp,
                    ExpiryTime =
                        DateTime.UtcNow.AddMinutes(5),
                    IsVerified = false
                };

            _context.OtpVerifications
                .Add(otpEntry);

            _context.SaveChanges();

            return Ok(new
            {
                success = true,
                message =
                    "OTP Sent Successfully",

                // REMOVE THIS IN PRODUCTION
                otp
            });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new
            {
                success = false,
                message =
                    "Error while sending OTP.",
                error = ex.Message
            });
        }
    }

    // VERIFY OTP
    [HttpPost("verify-otp")]
    public IActionResult VerifyOtp(
        VerifyOtpDto dto)
    {
        try
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            dto.Phone = dto.Phone.Trim();
            dto.Otp = dto.Otp.Trim();

            if (!dto.Otp.All(char.IsDigit))
            {
                return BadRequest(new
                {
                    message =
                        "OTP must contain digits only."
                });
            }

            var otpEntry =
                _context.OtpVerifications
                .Where(x =>
                    x.Phone == dto.Phone &&
                    x.IsVerified == false)
                .OrderByDescending(x => x.Id)
                .FirstOrDefault();

            if (otpEntry == null)
            {
                return BadRequest(new
                {
                    message = "OTP not found."
                });
            }

            if (otpEntry.ExpiryTime <
                DateTime.UtcNow)
            {
                return BadRequest(new
                {
                    message = "OTP Expired."
                });
            }

            if (otpEntry.Otp != dto.Otp)
            {
                return BadRequest(new
                {
                    message = "Invalid OTP."
                });
            }

            otpEntry.IsVerified = true;

            var user =
                _context.Users
                .FirstOrDefault(x =>
                    x.Phone == dto.Phone);

            if (user == null)
            {
                user = new User
                {
                    Name = "Customer",
                    Phone = dto.Phone,
                    Role = "Customer"
                };

                _context.Users.Add(user);

                _context.SaveChanges();
            }

            var token =
                _jwtHelper.GenerateToken(user);

            _context.SaveChanges();

            return Ok(new
            {
                success = true,
                message = "Login Successful",
                token,
                user = new
                {
                    user.Id,
                    user.Name,
                    user.Phone,
                    user.Role
                }
            });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new
            {
                success = false,
                message =
                    "Error while verifying OTP.",
                error = ex.Message
            });
        }
    }
}