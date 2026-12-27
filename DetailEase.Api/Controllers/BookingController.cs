using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using DetailEase.Api.Data;
using DetailEase.Api.Models;

namespace DetailEase.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BookingController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public BookingController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: api/Booking
        // Admin: Get all bookings
        [HttpGet]
        public async Task<IActionResult> GetBookings()
        {
            var bookings = await (
                from b in _context.Bookings
                join c in _context.Customers
                    on b.CustomerId equals c.UserId
                join v in _context.Vehicles
                    on b.VehicleId equals v.VehicleId
                join t in _context.TimeSlots
                    on b.SlotId equals t.TimeSlotId
                orderby b.CreatedAt descending
                select new
                {
                    bookingId = b.BookingId,
                    userId = b.CustomerId,
                    customerName = c.FullName,
                    email = c.Email,
                    phone = c.Phone,
                    carMake = v.Make,
                    carModel = v.Model,
                    plateNo = v.PlateNo,
                    date = t.SlotDate,
                    time = t.StartTime,
                    status = b.Status,
                    totalAmount = b.TotalAmount,
                    notes = b.Notes,
                    services = (
                        from bs in _context.BookingServices
                        join s in _context.Services
                            on bs.ServiceId equals s.ServiceId
                        where bs.BookingId == b.BookingId
                        select s.ServiceName
                    ).ToList()
                }
            ).AsNoTracking().ToListAsync();

            return Ok(bookings);
        }

        // GET: api/Booking/customer/1
        // Customer: Get booking history
        [HttpGet("customer/{userId}")]
        public async Task<IActionResult> GetCustomerBookings(int userId)
        {
            var customerExists = await _context.Customers
                .AnyAsync(c => c.UserId == userId);

            if (!customerExists)
            {
                return NotFound(new
                {
                    message = "Customer not found."
                });
            }

            var bookings = await (
                from b in _context.Bookings
                join v in _context.Vehicles
                    on b.VehicleId equals v.VehicleId
                join t in _context.TimeSlots
                    on b.SlotId equals t.TimeSlotId
                where b.CustomerId == userId
                orderby b.CreatedAt descending
                select new
                {
                    bookingId = b.BookingId,
                    carMake = v.Make,
                    carModel = v.Model,
                    plateNo = v.PlateNo,
                    date = t.SlotDate,
                    time = t.StartTime,
                    status = b.Status,
                    totalAmount = b.TotalAmount,
                    notes = b.Notes,
                    services = (
                        from bs in _context.BookingServices
                        join s in _context.Services
                            on bs.ServiceId equals s.ServiceId
                        where bs.BookingId == b.BookingId
                        select s.ServiceName
                    ).ToList()
                }
            ).AsNoTracking().ToListAsync();

            return Ok(new
            {
                totalBookings = bookings.Count,
                bookings = bookings,
                serviceHistory = bookings
            });
        }

        // GET: api/Booking/services
        [HttpGet("services")]
        public async Task<IActionResult> GetServices()
        {
            var services = await _context.Services
                .AsNoTracking()
                .Where(s => s.IsAvailable == true)
                .Select(s => new
                {
                    serviceId = s.ServiceId,
                    serviceName = s.ServiceName,
                    price = s.Price
                })
                .ToListAsync();

            return Ok(services);
        }

        // GET: api/Booking/slots?date=2026-12-26
        [HttpGet("slots")]
        public async Task<IActionResult> GetAvailableSlots(
            [FromQuery] DateTime date)
        {
            var startDate = date.Date;
            var nextDate = startDate.AddDays(1);

            var slots = await _context.TimeSlots
                .AsNoTracking()
                .Where(s =>
                    s.SlotDate >= startDate &&
                    s.SlotDate < nextDate &&
                    s.IsAvailable == true)
                .OrderBy(s => s.StartTime)
                .Select(s => new
                {
                    slotId = s.TimeSlotId,
                    date = s.SlotDate,
                    time = s.StartTime
                })
                .ToListAsync();

            return Ok(slots);
        }

        // POST: api/Booking
        // Create a booking
        [HttpPost]
        public async Task<IActionResult> CreateBooking(
            [FromBody] CreateBookingRequest request)
        {
            if (request == null ||
                request.UserId <= 0 ||
                string.IsNullOrWhiteSpace(request.CarMake) ||
                string.IsNullOrWhiteSpace(request.CarModel) ||
                string.IsNullOrWhiteSpace(request.PlateNo) ||
                request.BookingDate.Date < DateTime.Today ||
                string.IsNullOrWhiteSpace(request.BookingTime) ||
                request.ServiceIds == null ||
                request.ServiceIds.Count == 0)
            {
                return BadRequest(new
                {
                    message = "Please provide all required booking information."
                });
            }

            var customer = await _context.Customers
                .FindAsync(request.UserId);

            if (customer == null)
            {
                return NotFound(new
                {
                    message = "Customer not found."
                });
            }

            var serviceIds = request.ServiceIds
                .Distinct()
                .ToList();

            var services = await _context.Services
                .Where(s =>
                    serviceIds.Contains(s.ServiceId) &&
                    s.IsAvailable == true)
                .ToListAsync();

            if (services.Count != serviceIds.Count)
            {
                return BadRequest(new
                {
                    message = "One or more selected services are unavailable or do not exist."
                });
            }

            var slot = await _context.TimeSlots
                .FirstOrDefaultAsync(s =>
                    s.SlotDate >= request.BookingDate.Date &&
                    s.SlotDate < request.BookingDate.Date.AddDays(1) &&
                    s.StartTime == request.BookingTime &&
                    s.IsAvailable == true);

            if (slot == null)
            {
                return BadRequest(new
                {
                    message = "This appointment slot is unavailable. Please choose another time."
                });
            }

            await using var transaction =
                await _context.Database.BeginTransactionAsync();

            try
            {
                var vehicle = new Vehicle
                {
                    CustomerId = request.UserId,
                    Make = request.CarMake.Trim(),
                    Model = request.CarModel.Trim(),
                    PlateNo = request.PlateNo.Trim()
                };

                _context.Vehicles.Add(vehicle);
                await _context.SaveChangesAsync();

                var totalAmount = services.Sum(s => s.Price);

                var booking = new Booking
                {
                    CustomerId = request.UserId,
                    VehicleId = vehicle.VehicleId,
                    SlotId = slot.TimeSlotId,
                    Status = "Pending",
                    TotalAmount = totalAmount,
                    Notes = request.Notes,
                    CreatedAt = DateTime.UtcNow
                };

                _context.Bookings.Add(booking);
                await _context.SaveChangesAsync();

                foreach (var service in services)
                {
                    _context.BookingServices.Add(new BookingService
                    {
                        BookingId = booking.BookingId,
                        ServiceId = service.ServiceId,
                        PriceAtBooking = service.Price
                    });
                }

                slot.IsAvailable = false;

                await _context.SaveChangesAsync();
                await transaction.CommitAsync();

                return Ok(new
                {
                    success = true,
                    message = "Your appointment has been booked successfully!",
                    bookingId = booking.BookingId,
                    totalAmount = booking.TotalAmount,
                    status = booking.Status
                });
            }
            catch
            {
                await transaction.RollbackAsync();

                return StatusCode(500, new
                {
                    success = false,
                    message = "Booking could not be created. Please try again."
                });
            }
        }

        // PUT: api/Booking/1/status
        // Admin: Update booking status
        [HttpPut("{bookingId}/status")]
        public async Task<IActionResult> UpdateBookingStatus(
            int bookingId,
            [FromBody] UpdateBookingStatusRequest request)
        {
            if (request == null ||
                string.IsNullOrWhiteSpace(request.Status))
            {
                return BadRequest(new
                {
                    message = "Please provide a booking status."
                });
            }

            var newStatus = request.Status.Trim().ToLowerInvariant();

            var allowedStatuses = new[]
            {
                "pending",
                "confirmed",
                "completed",
                "cancelled"
            };

            if (!allowedStatuses.Contains(newStatus))
            {
                return BadRequest(new
                {
                    message = "Invalid status. Allowed statuses: Pending, Confirmed, Completed, Cancelled."
                });
            }

            var booking = await _context.Bookings
                .FirstOrDefaultAsync(b => b.BookingId == bookingId);

            if (booking == null)
            {
                return NotFound(new
                {
                    message = "Booking not found."
                });
            }

            booking.Status = char.ToUpper(newStatus[0]) +
                             newStatus.Substring(1);

            await _context.SaveChangesAsync();

            return Ok(new
            {
                success = true,
                message = "Booking status updated successfully.",
                bookingId = booking.BookingId,
                status = booking.Status
            });
        }
    }

    public class CreateBookingRequest
    {
        public int UserId { get; set; }
        public string CarMake { get; set; } = "";
        public string CarModel { get; set; } = "";
        public string PlateNo { get; set; } = "";
        public DateTime BookingDate { get; set; }
        public string BookingTime { get; set; } = "";
        public List<int> ServiceIds { get; set; } = new();
        public string? Notes { get; set; }
    }

    public class UpdateBookingStatusRequest
    {
        public string Status { get; set; } = "";
    }
}