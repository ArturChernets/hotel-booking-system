using Microsoft.EntityFrameworkCore;
using HotelBooking.API.Data.Repositories.Interfaces;
using HotelBooking.API.Models.Entities;

namespace HotelBooking.API.Data.Repositories.Implementations
{
    public class EmployeeRoomRepository : Repository<EmployeeRoom>, IEmployeeRoomRepository
    {
        public EmployeeRoomRepository(HotelDbContext context) : base(context)
        {
        }

        public async Task<IEnumerable<EmployeeRoom>> GetByEmployeeIdAsync(int employeeId)
        {
            return await _dbSet
                .Include(er => er.Room)
                .Where(er => er.EmployeeId == employeeId)
                .ToListAsync();
        }

        public async Task<IEnumerable<EmployeeRoom>> GetByRoomIdAsync(int roomId)
        {
            return await _dbSet
                .Include(er => er.Employee)
                .Where(er => er.RoomId == roomId)
                .ToListAsync();
        }

        public async Task<bool> RelationshipExistsAsync(int employeeId, int roomId)
        {
            return await _dbSet
                .AnyAsync(er => er.EmployeeId == employeeId && er.RoomId == roomId);
        }

        public async Task<EmployeeRoom?> GetByEmployeeAndRoomAsync(int employeeId, int roomId)
        {
            return await _dbSet
                .Include(er => er.Employee)
                .Include(er => er.Room)
                .FirstOrDefaultAsync(er => er.EmployeeId == employeeId && er.RoomId == roomId);
        }

        public async Task<IEnumerable<EmployeeRoom>> GetWithDetailsAsync()
        {
            return await _dbSet
                .Include(er => er.Employee)
                .Include(er => er.Room)
                .ToListAsync();
        }
    }
}