using AutoMapper;
using HotelBooking.API.Data.Repositories.Interfaces;
using HotelBooking.API.Models.Entities;
using HotelBooking.API.Models.ViewModels.Room;
using HotelBooking.API.Services.Interfaces;

namespace HotelBooking.API.Services.Implementations
{
    public class RoomService : IRoomService
    {
        private readonly IRoomRepository _roomRepository;
        private readonly IMapper _mapper;

        public RoomService(IRoomRepository roomRepository, IMapper mapper)
        {
            _roomRepository = roomRepository;
            _mapper = mapper;
        }

        public async Task<IEnumerable<RoomViewModel>> GetAllRoomsAsync()
        {
            var rooms = await _roomRepository.GetAllAsync();
            return _mapper.Map<IEnumerable<RoomViewModel>>(rooms);
        }

        public async Task<RoomViewModel?> GetRoomByIdAsync(int id)
        {
            var room = await _roomRepository.GetByIdAsync(id);
            return _mapper.Map<RoomViewModel>(room);
        }

        public async Task<RoomViewModel> CreateRoomAsync(CreateRoomRequest request)
        {
            var room = new Room(
                request.Type,
                request.Price,
                request.Capacity,
                request.Status ?? "available"
            );

            var createdRoom = await _roomRepository.AddAsync(room);
            return _mapper.Map<RoomViewModel>(createdRoom);
        }

        public async Task<RoomViewModel?> UpdateRoomAsync(int id, UpdateRoomRequest request)
        {
            var existingRoom = await _roomRepository.GetByIdAsync(id);
            if (existingRoom == null)
                return null;

            existingRoom.Update(
                request.Type,
                request.Price,
                request.Capacity,
                request.Status ?? "available"
            );

            var updatedRoom = await _roomRepository.UpdateAsync(existingRoom);
            return _mapper.Map<RoomViewModel>(updatedRoom);
        }

        public async Task<bool> DeleteRoomAsync(int id)
        {
            return await _roomRepository.DeleteAsync(id);
        }

        public async Task<bool> RoomExistsAsync(int id)
        {
            return await _roomRepository.ExistsAsync(id);
        }

        public async Task<IEnumerable<RoomViewModel>> GetAvailableRoomsAsync(DateTime startDate, DateTime endDate)
        {
            var rooms = await _roomRepository.GetAvailableRoomsAsync(startDate, endDate);
            return _mapper.Map<IEnumerable<RoomViewModel>>(rooms);
        }

        public async Task<bool> IsRoomAvailableAsync(int roomId, DateTime startDate, DateTime endDate, int? excludeBookingId = null)
        {
            return await _roomRepository.IsRoomAvailableAsync(roomId, startDate, endDate, excludeBookingId);
        }
    }
}