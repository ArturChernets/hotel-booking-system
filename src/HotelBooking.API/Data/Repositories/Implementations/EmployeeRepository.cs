using Microsoft.EntityFrameworkCore;
using HotelBooking.API.Data.Repositories.Interfaces;
using HotelBooking.API.Models.Entities;

namespace HotelBooking.API.Data.Repositories.Implementations
{
    public class EmployeeRepository : Repository<Employee>, IEmployeeRepository
    {
        public EmployeeRepository(HotelDbContext context) : base(context)
        {
        }

        public async Task<Employee?> GetByEmailAsync(string email)
        {
            return await _dbSet.FirstOrDefaultAsync(e => e.Email == email);
        }

        public async Task<bool> EmailExistsAsync(string email, int? excludeEmployeeId = null)
        {
            var query = _dbSet.Where(e => e.Email == email);
            
            if (excludeEmployeeId.HasValue)
            {
                query = query.Where(e => e.Id != excludeEmployeeId.Value);
            }

            return await query.AnyAsync();
        }

        public async Task<IEnumerable<Employee>> GetEmployeesByRoleAsync(string role)
        {
            return await _dbSet
                .Where(e => e.Role.ToLower() == role.ToLower())
                .ToListAsync();
        }

        public async Task<IEnumerable<Employee>> GetEmployeesWithRoomsAsync()
        {
            return await _dbSet
                .Include(e => e.EmployeeRooms)
                .ThenInclude(er => er.Room)
                .ToListAsync();
        }
    }
}