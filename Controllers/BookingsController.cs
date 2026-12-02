
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MovieTicketBooking.Constants;
using MovieTicketBooking.DTOs.Bookings;
using MovieTicketBooking.Services.Interfaces;

namespace MovieTicketBooking.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = UserRoles.Customer + "," + UserRoles.Admin)]
    public class BookingsController : ControllerBase
    {
        private readonly IBookingService _bookingService;

        public BookingsController(IBookingService bookingService)
        {
            _bookingService = bookingService;
        }

        private int GetCurrentUserId()
        {
            var userId = User.FindFirstValue(
                ClaimTypes.NameIdentifier);

            if (!int.TryParse(userId, out var id) || id <= 0)
            {
                throw new UnauthorizedAccessException(
                    "Invalid authenticated user ID.");
            }

            return id;
        }

        private bool IsAdmin()
        {
            return User.IsInRole(UserRoles.Admin);
        }

        // POST: api/bookings
        [HttpPost]
        public async Task<IActionResult> CreateBooking(
            [FromBody] CreateBookingRequest request)
        {
            if (!await _bookingService.ShowExistsAsync(
                    request.ShowId))
            {
                return BadRequest(
                    "The specified show does not exist.");
            }

            try
            {
                int userId = GetCurrentUserId();

                var booking = await _bookingService.CreateAsync(
                    request, userId);

                return CreatedAtAction(
                    nameof(GetBookingById),
                    new { id = booking.BookingId },
                    booking);
            }
            catch (UnauthorizedAccessException ex)
            {
                return Unauthorized(ex.Message);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(ex.Message);
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(ex.Message);
            }
        }

        // GET: api/bookings
        [HttpGet]
        public async Task<IActionResult> GetAllBookings(
            [FromQuery] int? showId,
            [FromQuery] string? status)
        {
            if (showId.HasValue && showId.Value <= 0)
            {
                return BadRequest(
                    "ShowId must be greater than zero.");
            }

            if (!string.IsNullOrWhiteSpace(status))
            {
                status = status.Trim();

                if (!status.Equals(
                        "Confirmed",
                        StringComparison.OrdinalIgnoreCase) &&
                    !status.Equals(
                        "Cancelled",
                        StringComparison.OrdinalIgnoreCase))
                {
                    return BadRequest(
                        "Status must be Confirmed or Cancelled.");
                }

                status = status.Equals(
                    "Confirmed",
                    StringComparison.OrdinalIgnoreCase)
                    ? "Confirmed"
                    : "Cancelled";
            }

            if (showId.HasValue &&
                !await _bookingService.ShowExistsAsync(
                    showId.Value))
            {
                return NotFound("Show not found.");
            }

            int? userId = IsAdmin()
                ? null
                : GetCurrentUserId();

            var bookings = await _bookingService.GetAllAsync(
                showId, status, userId);

            return Ok(bookings);
        }

        // GET: api/bookings/1
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetBookingById(int id)
        {
            if (id <= 0)
            {
                return BadRequest(
                    "Booking ID must be greater than zero.");
            }

            int? userId = IsAdmin()
                ? null
                : GetCurrentUserId();

            var booking = await _bookingService.GetByIdAsync(
                id, userId);

            if (booking == null)
            {
                return NotFound("Booking not found.");
            }

            return Ok(booking);
        }

        // GET: api/bookings/show/1
        [HttpGet("show/{showId:int}")]
        public async Task<IActionResult> GetBookingsByShow(
            int showId)
        {
            if (showId <= 0)
            {
                return BadRequest(
                    "Show ID must be greater than zero.");
            }

            if (!await _bookingService.ShowExistsAsync(showId))
            {
                return NotFound("Show not found.");
            }

            int? userId = IsAdmin()
                ? null
                : GetCurrentUserId();

            var bookings =
                await _bookingService.GetByShowIdAsync(
                    showId, userId);

            return Ok(bookings);
        }

        // PUT: api/bookings/1/cancel
        [HttpPut("{id:int}/cancel")]
        public async Task<IActionResult> CancelBooking(int id)
        {
            if (id <= 0)
            {
                return BadRequest(
                    "Booking ID must be greater than zero.");
            }

            try
            {
                int? userId = IsAdmin()
                    ? null
                    : GetCurrentUserId();

                var booking =
                    await _bookingService.CancelAsync(id, userId);

                if (booking == null)
                {
                    return NotFound("Booking not found.");
                }

                return Ok(booking);
            }
            catch (UnauthorizedAccessException ex)
            {
                return Unauthorized(ex.Message);
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(ex.Message);
            }
        }
    }
}
