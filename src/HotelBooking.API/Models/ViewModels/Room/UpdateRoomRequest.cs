using System.ComponentModel.DataAnnotations;

namespace HotelBooking.API.Models.ViewModels.Room
{
    public class UpdateRoomRequest
    {
        [Required(ErrorMessage = "Room type is required")]
        [StringLength(20, ErrorMessage = "Room type cannot be longer than 20 characters")]
        public string Type { get; set; } = string.Empty;

        [Required(ErrorMessage = "Price is required")]
        [Range(0, double.MaxValue, ErrorMessage = "Price must be positive")]
        public decimal Price { get; set; }

        [Required(ErrorMessage = "Capacity is required")]
        [Range(1, int.MaxValue, ErrorMessage = "Capacity must be at least 1")]
        public int Capacity { get; set; }

        [StringLength(20)]
        public string? Status { get; set; }
    }
}