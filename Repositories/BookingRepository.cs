
using Microsoft.EntityFrameworkCore;
using MovieTicketBooking.Data;
using MovieTicketBooking.Models;
using MovieTicketBooking.Repositories.Interfaces;

namespace MovieTicketBooking.Repositories
{
    public class BookingRepository : IBookingRepository
    {
        private readonly ApplicationDbContext _context;

        public BookingRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        private IQueryable<Booking> BookingQuery()
        {
            return _context.Bookings
                .AsNoTracking()
                .Include(b => b.Show)
                    .ThenInclude(s => s.Movie)
                .Include(b => b.Show)
                    .ThenInclude(s => s.Screen)
                        .ThenInclude(sc => sc.Theatre)
                .Include(b => b.BookingSeats)
                    .ThenInclude(bs => bs.Seat);
        }

        public async Task<List<Booking>> GetAllAsync(
            int? showId,
            string? status,
            int? userId)
        {
            var query = BookingQuery();

            if (userId.HasValue)
            {
                query = query.Where(
                    b => b.UserId == userId.Value);
            }

            if (showId.HasValue)
            {
                query = query.Where(
                    b => b.ShowId == showId.Value);
            }

            if (!string.IsNullOrWhiteSpace(status))
            {
                query = query.Where(
                    b => b.Status == status);
            }

            return await query
                .OrderByDescending(b => b.BookingDate)
                .ToListAsync();
        }

        public async Task<Booking?> GetByIdAsync(
            int id,
            int? userId)
        {
            var query = BookingQuery()
                .Where(b => b.BookingId == id);

            if (userId.HasValue)
            {
                query = query.Where(
                    b => b.UserId == userId.Value);
            }

            return await query.FirstOrDefaultAsync();
        }

        public async Task<List<Booking>> GetByShowIdAsync(
            int showId,
            int? userId)
        {
            var query = BookingQuery()
                .Where(b => b.ShowId == showId);

            if (userId.HasValue)
            {
                query = query.Where(
                    b => b.UserId == userId.Value);
            }

            return await query
                .OrderByDescending(b => b.BookingDate)
                .ToListAsync();
        }

        public async Task<bool> ShowExistsAsync(int showId)
        {
            return await _context.Shows
                .AnyAsync(s => s.ShowId == showId);
        }

        public async Task<Booking> CreateAsync(
            Booking booking,
            List<int> seatIds)
        {
            if (seatIds.Count == 0)
            {
                throw new InvalidOperationException(
                    "Select at least one seat.");
            }

            if (seatIds.Distinct().Count() != seatIds.Count)
            {
                throw new InvalidOperationException(
                    "Duplicate seat IDs are not allowed.");
            }

            await using var transaction =
                await _context.Database.BeginTransactionAsync();

            var show = await _context.Shows
                .FirstOrDefaultAsync(
                    s => s.ShowId == booking.ShowId);

            if (show == null)
            {
                throw new KeyNotFoundException("Show not found.");
            }

            var requestedShowSeats = await _context.ShowSeats
                .Where(ss =>
                    ss.ShowId == booking.ShowId &&
                    seatIds.Contains(ss.SeatId))
                .ToListAsync();

            if (requestedShowSeats.Count != seatIds.Count)
            {
                throw new InvalidOperationException(
                    "One or more selected seats do not belong to this show.");
            }

            if (requestedShowSeats.Any(
                    ss => ss.Status != "Available"))
            {
                throw new InvalidOperationException(
                    "One or more selected seats are no longer available.");
            }

            decimal seatPrice = show.TicketPrice;

            booking.TotalAmount = seatPrice * seatIds.Count;
            booking.BookingDate = DateTime.UtcNow;
            booking.Status = "Confirmed";

            _context.Bookings.Add(booking);

            await _context.SaveChangesAsync();

            booking.BookingReference =
                $"MOV{booking.BookingId}";

            var bookingSeats = requestedShowSeats.Select(ss =>
                new BookingSeat
                {
                    BookingId = booking.BookingId,
                    SeatId = ss.SeatId,
                    Price = seatPrice
                }).ToList();

            _context.BookingSeats.AddRange(bookingSeats);

            foreach (var showSeat in requestedShowSeats)
            {
                showSeat.Status = "Booked";
            }

            await _context.SaveChangesAsync();

            await transaction.CommitAsync();

            return (await GetByIdAsync(
                booking.BookingId, null))!;
        }

        public async Task<Booking?> CancelAsync(
            int id,
            int? userId)
        {
            await using var transaction =
                await _context.Database.BeginTransactionAsync();

            var query = _context.Bookings
                .Include(b => b.BookingSeats)
                .Where(b => b.BookingId == id);

            if (userId.HasValue)
            {
                query = query.Where(
                    b => b.UserId == userId.Value);
            }

            var booking = await query.FirstOrDefaultAsync();

            if (booking == null)
            {
                return null;
            }

            if (booking.Status != "Confirmed")
            {
                throw new InvalidOperationException(
                    "Only confirmed bookings can be cancelled.");
            }

            var seatIds = booking.BookingSeats
                .Select(bs => bs.SeatId)
                .ToList();

            var showSeats = await _context.ShowSeats
                .Where(ss =>
                    ss.ShowId == booking.ShowId &&
                    seatIds.Contains(ss.SeatId))
                .ToListAsync();

            booking.Status = "Cancelled";

            foreach (var showSeat in showSeats)
            {
                showSeat.Status = "Available";
            }

            await _context.SaveChangesAsync();

            await transaction.CommitAsync();

            return await GetByIdAsync(id, null);
        }
    }
}
