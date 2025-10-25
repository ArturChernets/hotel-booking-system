using HotelBooking.API.Models.Entities;

namespace HotelBooking.API.Data.Repositories.Interfaces
{
    public interface IBookingRepository : IRepository<Booking>
    {
        Task<Booking?> GetWithDetailsAsync(int id);
        Task<IEnumerable<Booking>> GetBookingsByCustomerAsync(int customerId);
        Task<IEnumerable<Booking>> GetBookingsByRoomAsync(int roomId);
        Task<IEnumerable<Booking>> GetBookingsByDateRangeAsync(DateTime startDate, DateTime endDate);
        Task<IEnumerable<Booking>> GetBookingsWithDetailsAsync();
        Task<bool> HasActiveBookingsAsync(int customerId);
    }
}