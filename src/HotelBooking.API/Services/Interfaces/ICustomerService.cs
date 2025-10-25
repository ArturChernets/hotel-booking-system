using HotelBooking.API.Models.ViewModels.Customer;

namespace HotelBooking.API.Services.Interfaces
{
    public interface ICustomerService
    {
        Task<IEnumerable<CustomerViewModel>> GetAllCustomersAsync();
        Task<CustomerViewModel?> GetCustomerByIdAsync(int id);
        Task<CustomerViewModel> CreateCustomerAsync(CreateCustomerRequest request);
        Task<CustomerViewModel?> UpdateCustomerAsync(int id, UpdateCustomerRequest request);
        Task<bool> DeleteCustomerAsync(int id);
        Task<bool> CustomerExistsAsync(int id);
        Task<bool> EmailExistsAsync(string email, int? excludeCustomerId = null);
    }
}