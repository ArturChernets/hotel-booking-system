using AutoMapper;
using HotelBooking.API.Data.Repositories.Interfaces;
using HotelBooking.API.Models.Entities;
using HotelBooking.API.Models.ViewModels.Customer;
using HotelBooking.API.Services.Interfaces;

namespace HotelBooking.API.Services.Implementations
{
    public class CustomerService : ICustomerService
    {
        private readonly ICustomerRepository _customerRepository;
        private readonly IMapper _mapper;

        public CustomerService(ICustomerRepository customerRepository, IMapper mapper)
        {
            _customerRepository = customerRepository;
            _mapper = mapper;
        }

        public async Task<IEnumerable<CustomerViewModel>> GetAllCustomersAsync()
        {
            var customers = await _customerRepository.GetAllAsync();
            return _mapper.Map<IEnumerable<CustomerViewModel>>(customers);
        }

        public async Task<CustomerViewModel?> GetCustomerByIdAsync(int id)
        {
            var customer = await _customerRepository.GetByIdAsync(id);
            return _mapper.Map<CustomerViewModel>(customer);
        }

        public async Task<CustomerViewModel> CreateCustomerAsync(CreateCustomerRequest request)
        {
            if (await _customerRepository.EmailExistsAsync(request.Email))
            {
                throw new InvalidOperationException($"Customer with email '{request.Email}' already exists.");
            }

            var customer = new Customer(
                request.FirstName,
                request.LastName,
                request.Email,
                request.PhoneNumber
            );

            var createdCustomer = await _customerRepository.AddAsync(customer);
            return _mapper.Map<CustomerViewModel>(createdCustomer);
        }

        public async Task<CustomerViewModel?> UpdateCustomerAsync(int id, UpdateCustomerRequest request)
        {
            var existingCustomer = await _customerRepository.GetByIdAsync(id);
            if (existingCustomer == null)
                return null;

            if (await _customerRepository.EmailExistsAsync(request.Email, id))
            {
                throw new InvalidOperationException($"Customer with email '{request.Email}' already exists.");
            }

            existingCustomer.Update(
                request.FirstName,
                request.LastName,
                request.Email,
                request.PhoneNumber
            );

            var updatedCustomer = await _customerRepository.UpdateAsync(existingCustomer);
            return _mapper.Map<CustomerViewModel>(updatedCustomer);
        }

        public async Task<bool> DeleteCustomerAsync(int id)
        {
            return await _customerRepository.DeleteAsync(id);
        }

        public async Task<bool> CustomerExistsAsync(int id)
        {
            return await _customerRepository.ExistsAsync(id);
        }

        public async Task<bool> EmailExistsAsync(string email, int? excludeCustomerId = null)
        {
            return await _customerRepository.EmailExistsAsync(email, excludeCustomerId);
        }
    }
}