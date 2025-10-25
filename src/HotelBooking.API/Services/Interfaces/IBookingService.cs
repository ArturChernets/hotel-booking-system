using HotelBooking.API.Models.ViewModels.Booking;

namespace HotelBooking.API.Services.Interfaces
{
    public interface IBookingService
    {
        Task<IEnumerable<BookingViewModel>> GetAllBookingsAsync();
        Task<BookingViewModel?> GetBookingByIdAsync(int id);
        Task<BookingViewModel> CreateBookingAsync(CreateBookingRequest request);
        Task<BookingViewModel?> UpdateBookingAsync(int id, UpdateBookingRequest request);
        Task<bool> DeleteBookingAsync(int id);
        Task<bool> BookingExistsAsync(int id);
        Task<bool> IsRoomAvailableAsync(int roomId, DateTime startDate, DateTime endDate, int? excludeBookingId = null);
    }
}