using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Gaming_store.Models
{
    public class User
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "First name is required")]
        [StringLength(50)]
        public string FirstName { get; set; }

        [Required(ErrorMessage = "Last name is required")]
        [StringLength(50)]
        public string LastName { get; set; }

        [Required(ErrorMessage = "Password is required")]
        [DataType(DataType.Password)]
        [StringLength(100, MinimumLength = 6, ErrorMessage = "Password must be at least 6 characters long")]
        public string Password { get; set; }

        [NotMapped] // Keeps this out of the SQL Database tables entirely
        [Required(ErrorMessage = "Please confirm your password")]
        [DataType(DataType.Password)]
        [Compare("Password", ErrorMessage = "Passwords do not match")]
        public string ConfirmPassword { get; set; }

        [Required(ErrorMessage = "Email is required")]
        [EmailAddress(ErrorMessage = "Invalid email format")]
        public string EmailId { get; set; }
        
        [Required(ErrorMessage = "CNIC is required")]
        [RegularExpression(@"^\d{5}-\d{7}-\d{1}$", ErrorMessage = "CNIC must follow the XXXXX-XXXXXXX-X format")]
        public string Cnic { get; set; }

        [Required]
        public int AccessRole { get; set; } // int as specified in your image

        [Required]
        public bool Status { get; set; } // int as specified in your image

        [Required]
        [DataType(DataType.Date)]
        public DateTime DateOfJoining { get; set; } // Arrow link applied from your sketch

        [Required(ErrorMessage = "Address is required")]
        [StringLength(250)]
        public string Address { get; set; }
    }
}
