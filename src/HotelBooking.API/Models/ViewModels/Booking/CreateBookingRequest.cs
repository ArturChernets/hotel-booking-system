using System.ComponentModel.DataAnnotations;

namespace HotelBooking.API.Models.ViewModels.Booking
{
    public class CreateBookingRequest
    {
        [Required(ErrorMessage = "Start date is required")]
        public DateTime StartDate { get; set; }

        [Required(ErrorMessage = "End date is required")]
        public DateTime EndDate { get; set; }

        [Required(ErrorMessage = "Customer ID is required")]
        public int CustomerId { get; set; }

        [Required(ErrorMessage = "Room ID is required")]
        public int RoomId { get; set; }

        [StringLength(20)]
        public string? Status { get; set; }
    }
}