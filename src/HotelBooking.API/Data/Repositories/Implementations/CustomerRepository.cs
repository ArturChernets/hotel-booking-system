using Microsoft.EntityFrameworkCore;
using HotelBooking.API.Data.Repositories.Interfaces;
using HotelBooking.API.Models.Entities;

namespace HotelBooking.API.Data.Repositories.Implementations
{
    public class CustomerRepository : Repository<Customer>, ICustomerRepository
    {
        public CustomerRepository(HotelDbContext context) : base(context)
        {
        }

        public async Task<Customer?> GetByEmailAsync(string email)
        {
            return await _dbSet.FirstOrDefaultAsync(c => c.Email == email);
        }

        public async Task<bool> EmailExistsAsync(string email, int? excludeCustomerId = null)
        {
            var query = _dbSet.Where(c => c.Email == email);
            
            if (excludeCustomerId.HasValue)
            {
                query = query.Where(c => c.Id != excludeCustomerId.Value);
            }

            return await query.AnyAsync();
        }

        public async Task<IEnumerable<Customer>> GetCustomersWithBookingsAsync()
        {
            return await _dbSet
                .Include(c => c.Bookings)
                .ThenInclude(b => b.Room)
                .ToListAsync();
        }
    }
}