using System.ComponentModel.DataAnnotations;

namespace HotelBooking.API.Models.ViewModels.Booking
{
    public class BookingViewModel
    {
        public int Id { get; set; }

        [Required]
        public DateTime StartDate { get; set; }

        [Required]
        public DateTime EndDate { get; set; }

        [Required]
        [StringLength(20)]
        public string Status { get; set; } = string.Empty;

        [Required]
        public int CustomerId { get; set; }

        [Required]
        public int RoomId { get; set; }

        public string? CustomerName { get; set; }
        public string? RoomType { get; set; }
        public decimal? RoomPrice { get; set; }
    }
}