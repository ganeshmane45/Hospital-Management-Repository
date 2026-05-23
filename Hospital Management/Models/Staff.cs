using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace Hospital_Management.Models
{
    public class Staff : BaseEntity
    {
        [Required]
        [MaxLength(100)]
        public string FullName { get; set; } = string.Empty;

        [Required]
        [Phone]
        [MaxLength(10)]
        public string PhoneNumber { get; set; } = string.Empty;

        [Required]
        [MaxLength(100)]
        public string Role { get; set; } = string.Empty;

        [Required]
        [MaxLength(100)]
        public string Department { get; set; } = string.Empty;

        [Required]
        public decimal Salary { get; set; }

        [Required]
        public DateTime JoiningDate { get; set; } = DateTime.UtcNow;

        [Required]
        public string Password { get; set; } = string.Empty;

        [NotMapped]
        public string ConfirmPassword { get; set; } = string.Empty;

        public bool IsAvailable { get; set; } = true;

        public DateTime? UpdatedDate { get; set; }

        
        public string? ResetPasswordToken { get; set; }

        
        public DateTime? ResetPasswordExpiry { get; set; }

        // Foreign Key
        [ForeignKey("Hospital")]
        public int HospitalId { get; set; }

        public Hospital? Hospital { get; set; }
    }
}
