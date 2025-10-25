using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HotelBooking.API.Models.Entities
{
    [Table("rooms")]
    public class Room
    {
        private int _id;
        private string _type = string.Empty;
        private decimal _price;
        private string _status = "available";
        private int _capacity;

        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("id")]
        public int Id 
        { 
            get => _id; 
            set => _id = value; 
        }

        [Required]
        [StringLength(20)]
        [Column("type")]
        public string Type 
        { 
            get => _type; 
            set => _type = value ?? throw new ArgumentNullException(nameof(Type)); 
        }

        [Required]
        [Column("price", TypeName = "decimal(8,2)")]
        public decimal Price 
        { 
            get => _price; 
            set => _price = value >= 0 ? value : throw new ArgumentException("Price cannot be negative"); 
        }

        [Required]
        [StringLength(20)]
        [Column("status")]
        public string Status 
        { 
            get => _status; 
            set => _status = value ?? "available"; 
        }

        [Required]
        [Column("capacity")]
        public int Capacity 
        { 
            get => _capacity; 
            set => _capacity = value > 0 ? value : throw new ArgumentException("Capacity must be positive"); 
        }
        
        public virtual ICollection<Booking> Bookings { get; private set; } = new List<Booking>();
        public virtual ICollection<EmployeeRoom> EmployeeRooms { get; private set; } = new List<EmployeeRoom>();

        protected Room() { }

        public Room(string type, decimal price, int capacity, string status = "available")
        {
            Type = type;
            Price = price;
            Capacity = capacity;
            Status = status;
        }

        public void Update(string type, decimal price, int capacity, string status)
        {
            Type = type;
            Price = price;
            Capacity = capacity;
            Status = status;
        }

        public bool IsAvailable() => Status.ToLower() == "available";
    }
}