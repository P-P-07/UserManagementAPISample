using System.ComponentModel.DataAnnotations;

namespace UserManagementAPI.Models
{
    public class User
    {
        public int Id { get; set; }           // Unique identifier
        [Required(ErrorMessage = "First Name is required")]
        [StringLength(100, MinimumLength = 1)]
        public string FirstName { get; set; } // First name
        [Required(ErrorMessage = "Last Name is required")]
        [StringLength(100, MinimumLength = 1)]
        public string LastName { get; set; }  // Last name
        
        [Required(ErrorMessage = "Email is required")]
        [EmailAddress(ErrorMessage = "Invalid email format")]
        public string Email { get; set; }     // Email address
        public string Department { get; set; } // HR / IT / etc.
    }
}
