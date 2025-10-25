using AutoMapper;
using HotelBooking.API.Data.Repositories.Interfaces;
using HotelBooking.API.Models.Entities;
using HotelBooking.API.Models.ViewModels.Employee;
using HotelBooking.API.Services.Interfaces;

namespace HotelBooking.API.Services.Implementations
{
    public class EmployeeService : IEmployeeService
    {
        private readonly IEmployeeRepository _employeeRepository;
        private readonly IMapper _mapper;

        public EmployeeService(IEmployeeRepository employeeRepository, IMapper mapper)
        {
            _employeeRepository = employeeRepository;
            _mapper = mapper;
        }

        public async Task<IEnumerable<EmployeeViewModel>> GetAllEmployeesAsync()
        {
            var employees = await _employeeRepository.GetAllAsync();
            return _mapper.Map<IEnumerable<EmployeeViewModel>>(employees);
        }

        public async Task<EmployeeViewModel?> GetEmployeeByIdAsync(int id)
        {
            var employee = await _employeeRepository.GetByIdAsync(id);
            return _mapper.Map<EmployeeViewModel>(employee);
        }

        public async Task<EmployeeViewModel> CreateEmployeeAsync(CreateEmployeeRequest request)
        {
            if (await _employeeRepository.EmailExistsAsync(request.Email))
            {
                throw new InvalidOperationException($"Employee with email '{request.Email}' already exists.");
            }

            var employee = new Employee(
                request.FirstName,
                request.LastName,
                request.Email,
                request.PhoneNumber,
                request.Role,
                request.Salary
            );

            var createdEmployee = await _employeeRepository.AddAsync(employee);
            return _mapper.Map<EmployeeViewModel>(createdEmployee);
        }

        public async Task<EmployeeViewModel?> UpdateEmployeeAsync(int id, UpdateEmployeeRequest request)
        {
            var existingEmployee = await _employeeRepository.GetByIdAsync(id);
            if (existingEmployee == null)
                return null;

            if (await _employeeRepository.EmailExistsAsync(request.Email, id))
            {
                throw new InvalidOperationException($"Employee with email '{request.Email}' already exists.");
            }

            existingEmployee.Update(
                request.FirstName,
                request.LastName,
                request.Email,
                request.PhoneNumber,
                request.Role,
                request.Salary
            );

            var updatedEmployee = await _employeeRepository.UpdateAsync(existingEmployee);
            return _mapper.Map<EmployeeViewModel>(updatedEmployee);
        }

        public async Task<bool> DeleteEmployeeAsync(int id)
        {
            return await _employeeRepository.DeleteAsync(id);
        }

        public async Task<bool> EmployeeExistsAsync(int id)
        {
            return await _employeeRepository.ExistsAsync(id);
        }

        public async Task<bool> EmailExistsAsync(string email, int? excludeEmployeeId = null)
        {
            return await _employeeRepository.EmailExistsAsync(email, excludeEmployeeId);
        }
    }
}