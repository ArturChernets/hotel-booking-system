using AutoMapper;
using HotelBooking.API.Data.Repositories.Interfaces;
using HotelBooking.API.Models.Entities;
using HotelBooking.API.Models.ViewModels.Payment;
using HotelBooking.API.Services.Interfaces;

namespace HotelBooking.API.Services.Implementations
{
    public class PaymentService : IPaymentService
    {
        private readonly IPaymentRepository _paymentRepository;
        private readonly IBookingRepository _bookingRepository;
        private readonly IMapper _mapper;

        public PaymentService(
            IPaymentRepository paymentRepository,
            IBookingRepository bookingRepository,
            IMapper mapper)
        {
            _paymentRepository = paymentRepository;
            _bookingRepository = bookingRepository;
            _mapper = mapper;
        }

        public async Task<IEnumerable<PaymentViewModel>> GetAllPaymentsAsync()
        {
            var payments = await _paymentRepository.GetPaymentsWithBookingsAsync();
            return _mapper.Map<IEnumerable<PaymentViewModel>>(payments);
        }

        public async Task<PaymentViewModel?> GetPaymentByIdAsync(int id)
        {
            var payment = await _paymentRepository.GetByIdAsync(id);
            return _mapper.Map<PaymentViewModel>(payment);
        }

        public async Task<PaymentViewModel> CreatePaymentAsync(CreatePaymentRequest request)
        {
            if (!await _bookingRepository.ExistsAsync(request.BookingId))
            {
                throw new InvalidOperationException($"Booking with ID {request.BookingId} does not exist.");
            }

            var payment = new Payment(
                request.Amount,
                request.PaymentDate,
                request.PaymentMethod,
                request.BookingId
            );

            var createdPayment = await _paymentRepository.AddAsync(payment);
            createdPayment = await _paymentRepository.GetByBookingIdAsync(createdPayment.BookingId);
            return _mapper.Map<PaymentViewModel>(createdPayment);
        }

        public async Task<PaymentViewModel?> UpdatePaymentAsync(int id, UpdatePaymentRequest request)
        {
            var existingPayment = await _paymentRepository.GetByIdAsync(id);
            if (existingPayment == null)
                return null;

            if (!await _bookingRepository.ExistsAsync(request.BookingId))
            {
                throw new InvalidOperationException($"Booking with ID {request.BookingId} does not exist.");
            }

            existingPayment.Update(
                request.Amount,
                request.PaymentDate,
                request.PaymentMethod
            );

            var updatedPayment = await _paymentRepository.UpdateAsync(existingPayment);
            
            updatedPayment = await _paymentRepository.GetByBookingIdAsync(updatedPayment.BookingId);
            return _mapper.Map<PaymentViewModel>(updatedPayment);
        }

        public async Task<bool> DeletePaymentAsync(int id)
        {
            return await _paymentRepository.DeleteAsync(id);
        }

        public async Task<bool> PaymentExistsAsync(int id)
        {
            return await _paymentRepository.ExistsAsync(id);
        }

        public async Task<PaymentViewModel?> GetPaymentByBookingIdAsync(int bookingId)
        {
            var payment = await _paymentRepository.GetByBookingIdAsync(bookingId);
            return _mapper.Map<PaymentViewModel>(payment);
        }

        public async Task<decimal> GetTotalRevenueAsync(DateTime? startDate = null, DateTime? endDate = null)
        {
            return await _paymentRepository.GetTotalRevenueAsync(startDate, endDate);
        }
    }
}