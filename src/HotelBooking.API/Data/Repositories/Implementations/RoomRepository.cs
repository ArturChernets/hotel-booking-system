using Microsoft.EntityFrameworkCore;
using HotelBooking.API.Data.Repositories.Interfaces;
using HotelBooking.API.Models.Entities;

namespace HotelBooking.API.Data.Repositories.Implementations
{
    public class RoomRepository : Repository<Room>, IRoomRepository
    {
        public RoomRepository(HotelDbContext context) : base(context)
        {
        }

        public async Task<IEnumerable<Room>> GetAvailableRoomsAsync(DateTime startDate, DateTime endDate)
        {
            var bookedRoomIds = await _context.Bookings
                .Where(b => b.Status != "cancelled" &&
                           ((b.StartDate <= startDate && b.EndDate > startDate) ||
                            (b.StartDate < endDate && b.EndDate >= endDate) ||
                            (b.StartDate >= startDate && b.EndDate <= endDate)))
                .Select(b => b.RoomId)
                .Distinct()
                .ToListAsync();

            return await _dbSet
                .Where(r => r.Status == "available" && !bookedRoomIds.Contains(r.Id))
                .ToListAsync();
        }

        public async Task<bool> IsRoomAvailableAsync(int roomId, DateTime startDate, DateTime endDate, int? excludeBookingId = null)
        {
            var query = _context.Bookings
                .Where(b => b.RoomId == roomId && 
                           b.Status != "cancelled" &&
                           ((b.StartDate <= startDate && b.EndDate > startDate) ||
                            (b.StartDate < endDate && b.EndDate >= endDate) ||
                            (b.StartDate >= startDate && b.EndDate <= endDate)));

            if (excludeBookingId.HasValue)
            {
                query = query.Where(b => b.Id != excludeBookingId.Value);
            }

            return !await query.AnyAsync();
        }

        public async Task<IEnumerable<Room>> GetRoomsByTypeAsync(string type)
        {
            return await _dbSet
                .Where(r => r.Type.ToLower() == type.ToLower())
                .ToListAsync();
        }

        public async Task<IEnumerable<Room>> GetRoomsWithBookingsAsync()
        {
            return await _dbSet
                .Include(r => r.Bookings)
                .ThenInclude(b => b.Customer)
                .ToListAsync();
        }
    }
}