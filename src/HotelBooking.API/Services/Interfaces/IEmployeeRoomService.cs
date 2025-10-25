using HotelBooking.API.Models.ViewModels.EmployeeRoom;

namespace HotelBooking.API.Services.Interfaces
{
    public interface IEmployeeRoomService
    {
        Task<IEnumerable<EmployeeRoomViewModel>> GetAllEmployeeRoomsAsync();
        Task<EmployeeRoomViewModel?> GetEmployeeRoomByIdAsync(int id);
        Task<EmployeeRoomViewModel> CreateEmployeeRoomAsync(CreateEmployeeRoomRequest request);
        Task<EmployeeRoomViewModel?> UpdateEmployeeRoomAsync(int id, UpdateEmployeeRoomRequest request);
        Task<bool> DeleteEmployeeRoomAsync(int id);
        Task<bool> EmployeeRoomExistsAsync(int id);
        Task<bool> RelationshipExistsAsync(int employeeId, int roomId);
        Task<IEnumerable<EmployeeRoomViewModel>> GetByEmployeeIdAsync(int employeeId);
        Task<IEnumerable<EmployeeRoomViewModel>> GetByRoomIdAsync(int roomId);
    }
}