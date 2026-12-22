using System.ComponentModel.DataAnnotations;

namespace WBP.ViewModel
{
    public class RegisterViewModel
    {
        [Required]
        public string UserType { get; set; }  

        [Required(ErrorMessage = "First Name is required")]
        public string FirstName { get; set; }

        [Required(ErrorMessage = "Last Name is required")]
        public string LastName { get; set; }

        [Required(ErrorMessage = "Email is required")]
        [EmailAddress(ErrorMessage = "Invalid email format")]
        public string Email { get; set; }

        [Required(ErrorMessage = "Password is required")]
        [DataType(DataType.Password)]
        [MinLength(6, ErrorMessage = "Password must be at least 6 characters")]
        public string Password { get; set; }

        // ==========================================
        //   (Client Fields)
        // ==========================================
        public string? CompanyName { get; set; }

        // ==========================================
        //   (Freelancer Fields)
        // ==========================================
        public int? YearsOfExp { get; set; }
        public decimal? HourlyRate { get; set; }
    }
}