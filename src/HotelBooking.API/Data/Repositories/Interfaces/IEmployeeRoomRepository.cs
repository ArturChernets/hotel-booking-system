using HotelBooking.API.Models.Entities;

namespace HotelBooking.API.Data.Repositories.Interfaces
{
    public interface IEmployeeRoomRepository : IRepository<EmployeeRoom>
    {
        Task<IEnumerable<EmployeeRoom>> GetByEmployeeIdAsync(int employeeId);
        Task<IEnumerable<EmployeeRoom>> GetByRoomIdAsync(int roomId);
        Task<bool> RelationshipExistsAsync(int employeeId, int roomId);
        Task<EmployeeRoom?> GetByEmployeeAndRoomAsync(int employeeId, int roomId);
        Task<IEnumerable<EmployeeRoom>> GetWithDetailsAsync();
    }
}