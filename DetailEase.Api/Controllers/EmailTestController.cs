using Microsoft.AspNetCore.Mvc;
using DetailEase.Api.Services;

namespace DetailEase.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmailTestController : ControllerBase
    {
        private readonly EmailService _emailService;

        public EmailTestController(EmailService emailService)
        {
            _emailService = emailService;
        }

        [HttpPost("send")]
        public async Task<IActionResult> SendTestEmail(
            [FromBody] TestEmailRequest request)
        {
            try
            {
                await _emailService.SendOtpEmailAsync(
                    request.Email,
                    "123456"
                );

                return Ok(new
                {
                    message = "Test email sent successfully!"
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    message = "Email sending failed.",
                    error = ex.Message
                });
            }
        }
    }

    public class TestEmailRequest
    {
        public string Email { get; set; } = "";
    }
}