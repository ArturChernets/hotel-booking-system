using System.ComponentModel.DataAnnotations;

namespace HotelBooking.API.Models.ViewModels.Payment
{
    public class PaymentViewModel
    {
        public int Id { get; set; }

        [Required]
        [Range(0.01, double.MaxValue)]
        public decimal Amount { get; set; }

        [Required]
        public DateTime PaymentDate { get; set; }

        [Required]
        [StringLength(20)]
        public string PaymentMethod { get; set; } = string.Empty;

        [Required]
        public int BookingId { get; set; }

        public string? CustomerName { get; set; }
        public string? RoomType { get; set; }
    }
}