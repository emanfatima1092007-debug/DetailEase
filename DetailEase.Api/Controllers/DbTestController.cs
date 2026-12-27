using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using DetailEase.Api.Data;

namespace DetailEase.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class DbTestController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public DbTestController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> TestConnection()
        {
            try
            {
                bool connected = await _context.Database.CanConnectAsync();

                if (connected)
                {
                    return Ok("Database connected successfully!");
                }

                return StatusCode(500, "Database connection failed.");
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }
    }
}