using HotelBooking.API.Models.Entities;

namespace HotelBooking.API.Data.Repositories.Interfaces
{
    public interface ICustomerRepository : IRepository<Customer>
    {
        Task<Customer?> GetByEmailAsync(string email);
        Task<bool> EmailExistsAsync(string email, int? excludeCustomerId = null);
        Task<IEnumerable<Customer>> GetCustomersWithBookingsAsync();
    }
}   