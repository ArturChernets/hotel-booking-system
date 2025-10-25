using System.ComponentModel.DataAnnotations;

namespace HotelBooking.API.Models.ViewModels.EmployeeRoom
{
    public class EmployeeRoomViewModel
    {
        public int Id { get; set; }

        [Required]
        public int EmployeeId { get; set; }

        [Required]
        public int RoomId { get; set; }

        public string? EmployeeName { get; set; }
        public string? RoomType { get; set; }
    }
}