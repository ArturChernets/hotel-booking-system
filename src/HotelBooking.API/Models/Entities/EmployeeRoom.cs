using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HotelBooking.API.Models.Entities
{
    [Table("employee_room")]
    public class EmployeeRoom
    {
        private int _id;
        private int _employeeId;
        private int _roomId;

        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("id")]
        public int Id 
        { 
            get => _id; 
            set => _id = value; 
        }

        [Required]
        [Column("employee_id")]
        public int EmployeeId 
        { 
            get => _employeeId; 
            set => _employeeId = value; 
        }

        [Required]
        [Column("room_id")]
        public int RoomId 
        { 
            get => _roomId; 
            set => _roomId = value; 
        }

        [ForeignKey("EmployeeId")]
        public virtual Employee Employee { get; private set; } = null!;

        [ForeignKey("RoomId")]
        public virtual Room Room { get; private set; } = null!;

        protected EmployeeRoom() { }

        public EmployeeRoom(int employeeId, int roomId)
        {
            EmployeeId = employeeId;
            RoomId = roomId;
        }

        public void Update(int employeeId, int roomId)
        {
            EmployeeId = employeeId;
            RoomId = roomId;
        }
    }
}