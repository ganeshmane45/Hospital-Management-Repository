using System.ComponentModel.DataAnnotations;

namespace Hospital_Management.DTO
{
    public class StaffLogInDTO
    {
        [Required]
        [EmailAddress]
        [MaxLength(150)]
        public string Email { get; set; } = string.Empty;

        [Required]
        public string Password { get; set; } = string.Empty;
    }
}
