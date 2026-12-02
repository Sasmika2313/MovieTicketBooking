
using MovieTicketBooking.DTOs.Bookings;

namespace MovieTicketBooking.Services.Interfaces
{
    public interface IBookingService
    {
        Task<List<BookingResponse>> GetAllAsync(
            int? showId,
            string? status,
            int? userId);

        Task<BookingResponse?> GetByIdAsync(
            int id,
            int? userId);

        Task<List<BookingResponse>> GetByShowIdAsync(
            int showId,
            int? userId);

        Task<bool> ShowExistsAsync(int showId);

        Task<BookingResponse> CreateAsync(
            CreateBookingRequest request,
            int userId);

        Task<BookingResponse?> CancelAsync(
            int id,
            int? userId);
    }
}
