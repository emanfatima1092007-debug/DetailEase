using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using DetailEase.Api.Data;
using DetailEase.Api.Models;
using DetailEase.Api.Services;
using System.Security.Cryptography;
using System.ComponentModel.DataAnnotations;

namespace DetailEase.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CustomerTestController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly EmailService _emailService;

        private readonly PasswordHasher<PendingCustomerRegistration>
            _pendingHasher = new();

        private readonly PasswordHasher<Customer>
            _customerHasher = new();

        public CustomerTestController(
            ApplicationDbContext context,
            EmailService emailService)
        {
            _context = context;
            _emailService = emailService;
        }

        // GET: Display all customers
        [HttpGet]
        public async Task<IActionResult> GetCustomers()
        {
            var customers = await _context.Customers
                .Select(c => new
                {
                    c.UserId,
                    c.FullName,
                    c.Email,
                    c.Phone,
                    c.Role,
                    c.CreatedAt
                })
                .ToListAsync();

            return Ok(customers);
        }

        // POST: Register customer and send OTP
        [HttpPost("register")]
        public async Task<IActionResult> Register(
            [FromBody] OtpRegisterRequest request)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            string email = request.Email.Trim().ToLowerInvariant();

            bool emailExists = await _context.Customers
                .AnyAsync(c => c.Email.ToLower() == email);

            if (emailExists)
            {
                return BadRequest(new
                {
                    message = "This email is already registered."
                });
            }

            var pending = await _context.PendingCustomerRegistrations
                .FirstOrDefaultAsync(p => p.Email == email);

            var now = DateTime.UtcNow;

            if (pending != null &&
                (now - pending.LastOtpSentAt).TotalSeconds < 60)
            {
                return BadRequest(new
                {
                    message = "Please wait 60 seconds before requesting another OTP."
                });
            }

            string otp = RandomNumberGenerator
                .GetInt32(100000, 1000000).ToString();

            if (pending == null)
            {
                pending = new PendingCustomerRegistration
                {
                    Email = email,
                    CreatedAt = now
                };

                _context.PendingCustomerRegistrations.Add(pending);
            }

            pending.FullName = request.FullName.Trim();
            pending.Phone = request.Phone?.Trim();

            // Hash customer password
            pending.PasswordHash = _pendingHasher.HashPassword(
                pending,
                request.Password
            );

            // Hash OTP
            pending.OtpHash = _pendingHasher.HashPassword(
                pending,
                otp
            );

            pending.OtpExpiry = now.AddMinutes(5);
            pending.LastOtpSentAt = now;
            pending.FailedAttempts = 0;

            await _context.SaveChangesAsync();

            try
            {
                await _emailService.SendOtpEmailAsync(email, otp);

                return Ok(new
                {
                    message = "OTP sent successfully. Please verify your email.",
                    email = email
                });
            }
            catch
            {
                _context.PendingCustomerRegistrations.Remove(pending);
                await _context.SaveChangesAsync();

                return StatusCode(500, new
                {
                    message = "Could not send OTP email. Please try again."
                });
            }
        }

        // POST: Verify OTP and create customer account
        [HttpPost("verify-otp")]
        public async Task<IActionResult> VerifyOtp(
            [FromBody] VerifyOtpRequest request)
        {
            string email = request.Email.Trim().ToLowerInvariant();

            var pending = await _context.PendingCustomerRegistrations
                .FirstOrDefaultAsync(p => p.Email == email);

            if (pending == null)
            {
                return BadRequest(new
                {
                    message = "Registration not found. Please register again."
                });
            }

            if (pending.FailedAttempts >= 5)
            {
                return BadRequest(new
                {
                    message = "Too many incorrect attempts. Please request a new OTP."
                });
            }

            if (DateTime.UtcNow > pending.OtpExpiry)
            {
                return BadRequest(new
                {
                    message = "OTP has expired. Please request a new OTP."
                });
            }

            var result = _pendingHasher.VerifyHashedPassword(
                pending,
                pending.OtpHash,
                request.Otp.Trim()
            );

            if (result == PasswordVerificationResult.Failed)
            {
                pending.FailedAttempts++;

                await _context.SaveChangesAsync();

                return BadRequest(new
                {
                    message = "Invalid OTP. Please try again."
                });
            }

            bool emailExists = await _context.Customers
                .AnyAsync(c => c.Email.ToLower() == email);

            if (emailExists)
            {
                _context.PendingCustomerRegistrations.Remove(pending);
                await _context.SaveChangesAsync();

                return BadRequest(new
                {
                    message = "This email is already registered."
                });
            }

            var customer = new Customer
            {
                FullName = pending.FullName,
                Email = pending.Email,
                Phone = pending.Phone,
                Role = "Customer",
                CreatedAt = DateTime.UtcNow,

                // Transfer the existing password hash.
                // Never store the original password as plain text.
                PasswordHash = pending.PasswordHash
            };

            _context.Customers.Add(customer);

            // Remove temporary registration after successful verification
            _context.PendingCustomerRegistrations.Remove(pending);

            await _context.SaveChangesAsync();

            return Ok(new
            {
                message = "Email verified and registration successful!",
                userId = customer.UserId,
                fullName = customer.FullName,
                email = customer.Email,
                role = customer.Role
            });
        }

        // POST: Resend OTP
        [HttpPost("resend-otp")]
        public async Task<IActionResult> ResendOtp(
            [FromBody] ResendOtpRequest request)
        {
            string email = request.Email.Trim().ToLowerInvariant();

            var pending = await _context.PendingCustomerRegistrations
                .FirstOrDefaultAsync(p => p.Email == email);

            if (pending == null)
            {
                return BadRequest(new
                {
                    message = "Registration not found. Please register again."
                });
            }

            var now = DateTime.UtcNow;

            if ((now - pending.LastOtpSentAt).TotalSeconds < 60)
            {
                return BadRequest(new
                {
                    message = "Please wait 60 seconds before requesting another OTP."
                });
            }

            string otp = RandomNumberGenerator
                .GetInt32(100000, 1000000).ToString();

            pending.OtpHash = _pendingHasher.HashPassword(
                pending,
                otp
            );

            pending.OtpExpiry = now.AddMinutes(5);
            pending.LastOtpSentAt = now;
            pending.FailedAttempts = 0;

            await _context.SaveChangesAsync();

            try
            {
                await _emailService.SendOtpEmailAsync(email, otp);

                return Ok(new
                {
                    message = "A new OTP has been sent to your email."
                });
            }
            catch
            {
                return StatusCode(500, new
                {
                    message = "Could not resend OTP. Please try again."
                });
            }
        }

        // POST: Existing Customer Login
        [HttpPost("login")]
        public async Task<IActionResult> Login(
            [FromBody] LoginRequest request)
        {
            string email = request.Email.Trim().ToLowerInvariant();

            var customer = await _context.Customers
                .FirstOrDefaultAsync(c => c.Email.ToLower() == email);

            if (customer == null)
            {
                return Unauthorized(new
                {
                    message = "Invalid email or password."
                });
            }

            var result = _customerHasher.VerifyHashedPassword(
                customer,
                customer.PasswordHash,
                request.Password
            );

            if (result == PasswordVerificationResult.Failed)
            {
                return Unauthorized(new
                {
                    message = "Invalid email or password."
                });
            }

            return Ok(new
            {
                message = "Login successful!",
                userId = customer.UserId,
                fullName = customer.FullName,
                email = customer.Email,
                role = customer.Role
            });
        }
    }

    // Registration request
    public class OtpRegisterRequest
    {
        [Required]
        public string FullName { get; set; } = "";

        [Required]
        [EmailAddress]
        public string Email { get; set; } = "";

        public string? Phone { get; set; }

        [Required]
        [MinLength(8)]
        public string Password { get; set; } = "";
    }

    // OTP verification request
    public class VerifyOtpRequest
    {
        [Required]
        [EmailAddress]
        public string Email { get; set; } = "";

        [Required]
        [RegularExpression(@"^\d{6}$")]
        public string Otp { get; set; } = "";
    }

    // Resend OTP request
    public class ResendOtpRequest
    {
        [Required]
        [EmailAddress]
        public string Email { get; set; } = "";
    }
}