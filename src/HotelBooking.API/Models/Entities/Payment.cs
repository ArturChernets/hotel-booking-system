using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HotelBooking.API.Models.Entities
{
    [Table("payments")]
    public class Payment
    {
        private int _id;
        private decimal _amount;
        private DateTime _paymentDate;
        private string _paymentMethod = string.Empty;
        private int _bookingId;

        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("id")]
        public int Id 
        { 
            get => _id; 
            set => _id = value; 
        }

        [Required]
        [Column("amount", TypeName = "decimal(8,2)")]
        public decimal Amount 
        { 
            get => _amount; 
            set => _amount = value > 0 ? value : throw new ArgumentException("Amount must be positive"); 
        }

        [Required]
        [Column("payment_date")]
        public DateTime PaymentDate 
        { 
            get => _paymentDate; 
            set => _paymentDate = value; 
        }

        [Required]
        [StringLength(20)]
        [Column("payment_method")]
        public string PaymentMethod 
        { 
            get => _paymentMethod; 
            set => _paymentMethod = value ?? throw new ArgumentNullException(nameof(PaymentMethod)); 
        }

        [Required]
        [Column("booking_id")]
        public int BookingId 
        { 
            get => _bookingId; 
            set => _bookingId = value; 
        }

        [ForeignKey("BookingId")]
        public virtual Booking Booking { get; private set; } = null!;

        protected Payment() { }

        public Payment(decimal amount, DateTime paymentDate, string paymentMethod, int bookingId)
        {
            Amount = amount;
            PaymentDate = paymentDate;
            PaymentMethod = paymentMethod;
            BookingId = bookingId;
        }

        public void Update(decimal amount, DateTime paymentDate, string paymentMethod)
        {
            Amount = amount;
            PaymentDate = paymentDate;
            PaymentMethod = paymentMethod;
        }
    }
}