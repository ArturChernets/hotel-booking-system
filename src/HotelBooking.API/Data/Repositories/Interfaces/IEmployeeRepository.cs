using HotelBooking.API.Models.Entities;

namespace HotelBooking.API.Data.Repositories.Interfaces
{
    public interface IEmployeeRepository : IRepository<Employee>
    {
        Task<Employee?> GetByEmailAsync(string email);
        Task<bool> EmailExistsAsync(string email, int? excludeEmployeeId = null);
        Task<IEnumerable<Employee>> GetEmployeesByRoleAsync(string role);
        Task<IEnumerable<Employee>> GetEmployeesWithRoomsAsync();
    }
}