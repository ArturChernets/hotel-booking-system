using HotelBooking.API.Models.ViewModels.Payment;

namespace HotelBooking.API.Services.Interfaces
{
    public interface IPaymentService
    {
        Task<IEnumerable<PaymentViewModel>> GetAllPaymentsAsync();
        Task<PaymentViewModel?> GetPaymentByIdAsync(int id);
        Task<PaymentViewModel> CreatePaymentAsync(CreatePaymentRequest request);
        Task<PaymentViewModel?> UpdatePaymentAsync(int id, UpdatePaymentRequest request);
        Task<bool> DeletePaymentAsync(int id);
        Task<bool> PaymentExistsAsync(int id);
        Task<PaymentViewModel?> GetPaymentByBookingIdAsync(int bookingId);
        Task<decimal> GetTotalRevenueAsync(DateTime? startDate = null, DateTime? endDate = null);
    }
}