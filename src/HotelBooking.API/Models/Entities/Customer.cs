using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HotelBooking.API.Models.Entities
{
    [Table("customers")]
    public class Customer
    {
        private int _id;
        private string _firstName = string.Empty;
        private string _lastName = string.Empty;
        private string _email = string.Empty;
        private string _phoneNumber = string.Empty;

        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("id")]
        public int Id 
        { 
            get => _id; 
            set => _id = value; 
        }

        [Required]
        [StringLength(50)]
        [Column("first_name")]
        public string FirstName 
        { 
            get => _firstName; 
            set => _firstName = value ?? throw new ArgumentNullException(nameof(FirstName)); 
        }

        [Required]
        [StringLength(50)]
        [Column("last_name")]
        public string LastName 
        { 
            get => _lastName; 
            set => _lastName = value ?? throw new ArgumentNullException(nameof(LastName)); 
        }

        [Required]
        [EmailAddress]
        [StringLength(100)]
        [Column("email")]
        public string Email 
        { 
            get => _email; 
            set => _email = value ?? throw new ArgumentNullException(nameof(Email)); 
        }

        [Required]
        [Phone]
        [StringLength(20)]
        [Column("phone_number")]
        public string PhoneNumber 
        { 
            get => _phoneNumber; 
            set => _phoneNumber = value ?? throw new ArgumentNullException(nameof(PhoneNumber)); 
        }

        public virtual ICollection<Booking> Bookings { get; private set; } = new List<Booking>();

        protected Customer() { }

        public Customer(string firstName, string lastName, string email, string phoneNumber)
        {
            FirstName = firstName;
            LastName = lastName;
            Email = email;
            PhoneNumber = phoneNumber;
        }

        public void Update(string firstName, string lastName, string email, string phoneNumber)
        {
            FirstName = firstName;
            LastName = lastName;
            Email = email;
            PhoneNumber = phoneNumber;
        }
    }
}