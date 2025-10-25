using AutoMapper;
using HotelBooking.API.Data.Repositories.Interfaces;
using HotelBooking.API.Models.Entities;
using HotelBooking.API.Models.ViewModels.Booking;
using HotelBooking.API.Services.Interfaces;

namespace HotelBooking.API.Services.Implementations
{
    public class BookingService : IBookingService
    {
        private readonly IBookingRepository _bookingRepository;
        private readonly IRoomRepository _roomRepository;
        private readonly ICustomerRepository _customerRepository;
        private readonly IMapper _mapper;

        public BookingService(
            IBookingRepository bookingRepository,
            IRoomRepository roomRepository,
            ICustomerRepository customerRepository,
            IMapper mapper)
        {
            _bookingRepository = bookingRepository;
            _roomRepository = roomRepository;
            _customerRepository = customerRepository;
            _mapper = mapper;
        }

        public async Task<IEnumerable<BookingViewModel>> GetAllBookingsAsync()
        {
            var bookings = await _bookingRepository.GetBookingsWithDetailsAsync();
            return _mapper.Map<IEnumerable<BookingViewModel>>(bookings);
        }

        public async Task<BookingViewModel?> GetBookingByIdAsync(int id)
        {
            var booking = await _bookingRepository.GetWithDetailsAsync(id);
            return _mapper.Map<BookingViewModel>(booking);
        }

        public async Task<BookingViewModel> CreateBookingAsync(CreateBookingRequest request)
        {
            // Check if customer exists
            if (!await _customerRepository.ExistsAsync(request.CustomerId))
            {
                throw new InvalidOperationException($"Customer with ID {request.CustomerId} does not exist.");
            }

            // Check if room exists
            if (!await _roomRepository.ExistsAsync(request.RoomId))
            {
                throw new InvalidOperationException($"Room with ID {request.RoomId} does not exist.");
            }

            // Check room availability
            if (!await _roomRepository.IsRoomAvailableAsync(request.RoomId, request.StartDate, request.EndDate))
            {
                throw new InvalidOperationException("Room is not available for the selected dates.");
            }

            var booking = new Booking(
                request.StartDate,
                request.EndDate,
                request.CustomerId,
                request.RoomId,
                request.Status ?? "active"
            );

            var createdBooking = await _bookingRepository.AddAsync(booking);
            // Reload with details
            createdBooking = await _bookingRepository.GetWithDetailsAsync(createdBooking.Id);
            return _mapper.Map<BookingViewModel>(createdBooking);
        }

        public async Task<BookingViewModel?> UpdateBookingAsync(int id, UpdateBookingRequest request)
        {
            var existingBooking = await _bookingRepository.GetByIdAsync(id);
            if (existingBooking == null)
                return null;

            // Check if customer exists
            if (!await _customerRepository.ExistsAsync(request.CustomerId))
            {
                throw new InvalidOperationException($"Customer with ID {request.CustomerId} does not exist.");
            }

            // Check if room exists
            if (!await _roomRepository.ExistsAsync(request.RoomId))
            {
                throw new InvalidOperationException($"Room with ID {request.RoomId} does not exist.");
            }

            // Check room availability (excluding current booking)
            if (!await _roomRepository.IsRoomAvailableAsync(request.RoomId, request.StartDate, request.EndDate, id))
            {
                throw new InvalidOperationException("Room is not available for the selected dates.");
            }

            existingBooking.Update(
                request.StartDate,
                request.EndDate,
                request.CustomerId,
                request.RoomId,
                request.Status ?? "active"
            );

            var updatedBooking = await _bookingRepository.UpdateAsync(existingBooking);
            // Reload with details
            updatedBooking = await _bookingRepository.GetWithDetailsAsync(updatedBooking.Id);
            return _mapper.Map<BookingViewModel>(updatedBooking);
        }

        public async Task<bool> DeleteBookingAsync(int id)
        {
            return await _bookingRepository.DeleteAsync(id);
        }

        public async Task<bool> BookingExistsAsync(int id)
        {
            return await _bookingRepository.ExistsAsync(id);
        }

        public async Task<bool> IsRoomAvailableAsync(int roomId, DateTime startDate, DateTime endDate, int? excludeBookingId = null)
        {
            return await _roomRepository.IsRoomAvailableAsync(roomId, startDate, endDate, excludeBookingId);
        }
    }
}