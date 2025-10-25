using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HotelBooking.API.Models.Entities
{
    [Table("employees")]
    public class Employee
    {
        private int _id;
        private string _firstName = string.Empty;
        private string _lastName = string.Empty;
        private string _email = string.Empty;
        private string _phoneNumber = string.Empty;
        private string _role = string.Empty;
        private decimal _salary;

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

        [Required]
        [StringLength(20)]
        [Column("role")]
        public string Role 
        { 
            get => _role; 
            set => _role = value ?? throw new ArgumentNullException(nameof(Role)); 
        }

        [Required]
        [Column("salary", TypeName = "decimal(10,2)")]
        public decimal Salary 
        { 
            get => _salary; 
            set => _salary = value > 0 ? value : throw new ArgumentException("Salary must be positive"); 
        }

        public virtual ICollection<EmployeeRoom> EmployeeRooms { get; private set; } = new List<EmployeeRoom>();

        protected Employee() { }

        public Employee(string firstName, string lastName, string email, string phoneNumber, string role, decimal salary)
        {
            FirstName = firstName;
            LastName = lastName;
            Email = email;
            PhoneNumber = phoneNumber;
            Role = role;
            Salary = salary;
        }

        public void Update(string firstName, string lastName, string email, string phoneNumber, string role, decimal salary)
        {
            FirstName = firstName;
            LastName = lastName;
            Email = email;
            PhoneNumber = phoneNumber;
            Role = role;
            Salary = salary;
        }
    }
}