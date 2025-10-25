using HotelBooking.API.Models.ViewModels.Room;

namespace HotelBooking.API.Services.Interfaces
{
    public interface IRoomService
    {
        Task<IEnumerable<RoomViewModel>> GetAllRoomsAsync();
        Task<RoomViewModel?> GetRoomByIdAsync(int id);
        Task<RoomViewModel> CreateRoomAsync(CreateRoomRequest request);
        Task<RoomViewModel?> UpdateRoomAsync(int id, UpdateRoomRequest request);
        Task<bool> DeleteRoomAsync(int id);
        Task<bool> RoomExistsAsync(int id);
        Task<IEnumerable<RoomViewModel>> GetAvailableRoomsAsync(DateTime startDate, DateTime endDate);
        Task<bool> IsRoomAvailableAsync(int roomId, DateTime startDate, DateTime endDate, int? excludeBookingId = null);
    }
}