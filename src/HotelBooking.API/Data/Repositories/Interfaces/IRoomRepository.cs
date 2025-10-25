using HotelBooking.API.Models.Entities;

namespace HotelBooking.API.Data.Repositories.Interfaces
{
    public interface IRoomRepository : IRepository<Room>
    {
        Task<IEnumerable<Room>> GetAvailableRoomsAsync(DateTime startDate, DateTime endDate);
        Task<bool> IsRoomAvailableAsync(int roomId, DateTime startDate, DateTime endDate, int? excludeBookingId = null);
        Task<IEnumerable<Room>> GetRoomsByTypeAsync(string type);
        Task<IEnumerable<Room>> GetRoomsWithBookingsAsync();
    }
}