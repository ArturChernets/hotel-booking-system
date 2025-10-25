using Microsoft.EntityFrameworkCore;
using HotelBooking.API.Data.Repositories.Interfaces;
using HotelBooking.API.Models.Entities;

namespace HotelBooking.API.Data.Repositories.Implementations
{
    public class BookingRepository : Repository<Booking>, IBookingRepository
    {
        public BookingRepository(HotelDbContext context) : base(context)
        {
        }

        public async Task<Booking?> GetWithDetailsAsync(int id)
        {
            return await _dbSet
                .Include(b => b.Customer)
                .Include(b => b.Room)
                .Include(b => b.Payment)
                .FirstOrDefaultAsync(b => b.Id == id);
        }

        public async Task<IEnumerable<Booking>> GetBookingsByCustomerAsync(int customerId)
        {
            return await _dbSet
                .Include(b => b.Room)
                .Include(b => b.Payment)
                .Where(b => b.CustomerId == customerId)
                .ToListAsync();
        }

        public async Task<IEnumerable<Booking>> GetBookingsByRoomAsync(int roomId)
        {
            return await _dbSet
                .Include(b => b.Customer)
                .Include(b => b.Payment)
                .Where(b => b.RoomId == roomId)
                .ToListAsync();
        }

        public async Task<IEnumerable<Booking>> GetBookingsByDateRangeAsync(DateTime startDate, DateTime endDate)
        {
            return await _dbSet
                .Include(b => b.Customer)
                .Include(b => b.Room)
                .Where(b => b.StartDate >= startDate && b.EndDate <= endDate)
                .ToListAsync();
        }

        public async Task<IEnumerable<Booking>> GetBookingsWithDetailsAsync()
        {
            return await _dbSet
                .Include(b => b.Customer)
                .Include(b => b.Room)
                .Include(b => b.Payment)
                .ToListAsync();
        }

        public async Task<bool> HasActiveBookingsAsync(int customerId)
        {
            return await _dbSet
                .AnyAsync(b => b.CustomerId == customerId && b.Status == "active");
        }
    }
}