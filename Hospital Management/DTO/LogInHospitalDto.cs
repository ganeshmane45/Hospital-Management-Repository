using System.ComponentModel.DataAnnotations;

namespace Hospital_Management.DTO
{
    public class LogInHospitalDto
    {

        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Required]
        public string Password { get; set; } = string.Empty;
    }
}
