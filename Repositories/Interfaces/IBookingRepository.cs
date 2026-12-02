
using MovieTicketBooking.Models;

namespace MovieTicketBooking.Repositories.Interfaces
{
    public interface IBookingRepository
    {
        Task<List<Booking>> GetAllAsync(
            int? showId,
            string? status,
            int? userId);

        Task<Booking?> GetByIdAsync(
            int id,
            int? userId);

        Task<List<Booking>> GetByShowIdAsync(
            int showId,
            int? userId);

        Task<bool> ShowExistsAsync(int showId);

        Task<Booking> CreateAsync(
            Booking booking,
            List<int> seatIds);

        Task<Booking?> CancelAsync(
            int id,
            int? userId);
    }
}
