using System.ComponentModel.DataAnnotations;

namespace HotelBooking.API.Models.ViewModels.EmployeeRoom
{
    public class UpdateEmployeeRoomRequest
    {
        [Required(ErrorMessage = "Employee ID is required")]
        public int EmployeeId { get; set; }

        [Required(ErrorMessage = "Room ID is required")]
        public int RoomId { get; set; }
    }
}