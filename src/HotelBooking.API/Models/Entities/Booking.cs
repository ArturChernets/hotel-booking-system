using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HotelBooking.API.Models.Entities
{
    [Table("bookings")]
    public class Booking
    {
        private int _id;
        private DateTime _startDate;
        private DateTime _endDate;
        private string _status = "active";
        private int _customerId;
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
        [Column("start_date")]
        public DateTime StartDate 
        { 
            get => _startDate; 
            set => _startDate = value; 
        }

        [Required]
        [Column("end_date")]
        public DateTime EndDate 
        { 
            get => _endDate; 
            set
            {
                if (value < StartDate)
                    throw new ArgumentException("End date cannot be before start date");
                _endDate = value;
            }
        }

        [Required]
        [StringLength(20)]
        [Column("status")]
        public string Status 
        { 
            get => _status; 
            set => _status = value ?? "active"; 
        }

        [Required]
        [Column("customer_id")]
        public int CustomerId 
        { 
            get => _customerId; 
            set => _customerId = value; 
        }

        [Required]
        [Column("room_id")]
        public int RoomId 
        { 
            get => _roomId; 
            set => _roomId = value; 
        }

        [ForeignKey("CustomerId")]
        public virtual Customer Customer { get; private set; } = null!;

        [ForeignKey("RoomId")]
        public virtual Room Room { get; private set; } = null!;

        public virtual Payment? Payment { get; private set; }

        protected Booking() { }

        public Booking(DateTime startDate, DateTime endDate, int customerId, int roomId, string status = "active")
        {
            StartDate = startDate;
            EndDate = endDate;
            CustomerId = customerId;
            RoomId = roomId;
            Status = status;
        }

        public void Update(DateTime startDate, DateTime endDate, int customerId, int roomId, string status)
        {
            StartDate = startDate;
            EndDate = endDate;
            CustomerId = customerId;
            RoomId = roomId;
            Status = status;
        }

        public bool IsActive() => Status.ToLower() == "active";
        public bool IsCancelled() => Status.ToLower() == "cancelled";
    }
}