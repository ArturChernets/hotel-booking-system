using AutoMapper;
using HotelBooking.API.Data.Repositories.Interfaces;
using HotelBooking.API.Models.Entities;
using HotelBooking.API.Models.ViewModels.EmployeeRoom;
using HotelBooking.API.Services.Interfaces;

namespace HotelBooking.API.Services.Implementations
{
    public class EmployeeRoomService : IEmployeeRoomService
    {
        private readonly IEmployeeRoomRepository _employeeRoomRepository;
        private readonly IEmployeeRepository _employeeRepository;
        private readonly IRoomRepository _roomRepository;
        private readonly IMapper _mapper;

        public EmployeeRoomService(
            IEmployeeRoomRepository employeeRoomRepository,
            IEmployeeRepository employeeRepository,
            IRoomRepository roomRepository,
            IMapper mapper)
        {
            _employeeRoomRepository = employeeRoomRepository;
            _employeeRepository = employeeRepository;
            _roomRepository = roomRepository;
            _mapper = mapper;
        }

        public async Task<IEnumerable<EmployeeRoomViewModel>> GetAllEmployeeRoomsAsync()
        {
            var employeeRooms = await _employeeRoomRepository.GetWithDetailsAsync();
            return _mapper.Map<IEnumerable<EmployeeRoomViewModel>>(employeeRooms);
        }

        public async Task<EmployeeRoomViewModel?> GetEmployeeRoomByIdAsync(int id)
        {
            var employeeRoom = await _employeeRoomRepository.GetByIdAsync(id);
            return _mapper.Map<EmployeeRoomViewModel>(employeeRoom);
        }

        public async Task<EmployeeRoomViewModel> CreateEmployeeRoomAsync(CreateEmployeeRoomRequest request)
        {
            if (!await _employeeRepository.ExistsAsync(request.EmployeeId))
            {
                throw new InvalidOperationException($"Employee with ID {request.EmployeeId} does not exist.");
            }

            if (!await _roomRepository.ExistsAsync(request.RoomId))
            {
                throw new InvalidOperationException($"Room with ID {request.RoomId} does not exist.");
            }

            if (await _employeeRoomRepository.RelationshipExistsAsync(request.EmployeeId, request.RoomId))
            {
                throw new InvalidOperationException("This employee-room relationship already exists.");
            }

            var employeeRoom = new EmployeeRoom(
                request.EmployeeId,
                request.RoomId
            );

            var createdEmployeeRoom = await _employeeRoomRepository.AddAsync(employeeRoom);
            createdEmployeeRoom = await _employeeRoomRepository.GetByEmployeeAndRoomAsync(createdEmployeeRoom.EmployeeId, createdEmployeeRoom.RoomId);
            return _mapper.Map<EmployeeRoomViewModel>(createdEmployeeRoom);
        }

        public async Task<EmployeeRoomViewModel?> UpdateEmployeeRoomAsync(int id, UpdateEmployeeRoomRequest request)
        {
            var existingEmployeeRoom = await _employeeRoomRepository.GetByIdAsync(id);
            if (existingEmployeeRoom == null)
                return null;

            if (!await _employeeRepository.ExistsAsync(request.EmployeeId))
            {
                throw new InvalidOperationException($"Employee with ID {request.EmployeeId} does not exist.");
            }

            if (!await _roomRepository.ExistsAsync(request.RoomId))
            {
                throw new InvalidOperationException($"Room with ID {request.RoomId} does not exist.");
            }

            if (await _employeeRoomRepository.RelationshipExistsAsync(request.EmployeeId, request.RoomId) &&
                (existingEmployeeRoom.EmployeeId != request.EmployeeId || existingEmployeeRoom.RoomId != request.RoomId))
            {
                throw new InvalidOperationException("This employee-room relationship already exists.");
            }

            existingEmployeeRoom.Update(
                request.EmployeeId,
                request.RoomId
            );

            var updatedEmployeeRoom = await _employeeRoomRepository.UpdateAsync(existingEmployeeRoom);
            
            updatedEmployeeRoom = await _employeeRoomRepository.GetByEmployeeAndRoomAsync(updatedEmployeeRoom.EmployeeId, updatedEmployeeRoom.RoomId);
            return _mapper.Map<EmployeeRoomViewModel>(updatedEmployeeRoom);
        }

        public async Task<bool> DeleteEmployeeRoomAsync(int id)
        {
            return await _employeeRoomRepository.DeleteAsync(id);
        }

        public async Task<bool> EmployeeRoomExistsAsync(int id)
        {
            return await _employeeRoomRepository.ExistsAsync(id);
        }

        public async Task<bool> RelationshipExistsAsync(int employeeId, int roomId)
        {
            return await _employeeRoomRepository.RelationshipExistsAsync(employeeId, roomId);
        }

        public async Task<IEnumerable<EmployeeRoomViewModel>> GetByEmployeeIdAsync(int employeeId)
        {
            var employeeRooms = await _employeeRoomRepository.GetByEmployeeIdAsync(employeeId);
            return _mapper.Map<IEnumerable<EmployeeRoomViewModel>>(employeeRooms);
        }

        public async Task<IEnumerable<EmployeeRoomViewModel>> GetByRoomIdAsync(int roomId)
        {
            var employeeRooms = await _employeeRoomRepository.GetByRoomIdAsync(roomId);
            return _mapper.Map<IEnumerable<EmployeeRoomViewModel>>(employeeRooms);
        }
    }
}