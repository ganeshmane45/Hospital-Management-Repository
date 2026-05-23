using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Hospital_Management.Models
{
    public class Hospital : BaseEntity
    {

        [Required]
        [MaxLength(150)]
        public string HospitalName { get; set; } = string.Empty;

        [Phone]
        [RegularExpression(@"^[6-9]\d{9}$",
        ErrorMessage = "Enter valid mobile number")]
        public string? PhoneNumber { get; set; }

        [Phone]
        [MaxLength(15)]
        public string? AlternatePhoneNumber { get; set; }

        [Required]
        [RegularExpression(@"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[@$!%*?&]).+$",
        ErrorMessage = "Password must contain uppercase, lowercase, number and special character")]
        public string Password { get; set; }

        [Required]
        [NotMapped]
        [Compare("Password", ErrorMessage = "Password and confirm password  not match")]
        public string ConfirmPassword { get; set; } = string.Empty; //22

        [Required]
        [MaxLength(100)]
        public string RegistrationNumber { get; set; } = string.Empty;

        [Required]
        [MaxLength(100)]
        public string LicenseNumber { get; set; } = string.Empty;

        [MaxLength(100)]
        public string? HospitalType { get; set; }

        [MaxLength(250)]
        public string? Website { get; set; }

        [MaxLength(500)]
        public string? Description { get; set; }

        [Required]
        [MaxLength(250)]
        public string Address { get; set; } = string.Empty;

        [Required]
        [MaxLength(100)]
        public string City { get; set; } = string.Empty;

        [Required]
        [MaxLength(100)]
        public string State { get; set; } = string.Empty;

        [Required]
        [MaxLength(10)]
        public string Pincode { get; set; } = string.Empty;


        public bool EmergencyAvailable { get; set; }

        public bool AmbulanceAvailable { get; set; }

        public string? LogoUrl { get; set; }


        public bool IsApproved { get; set; } = false;

        public bool IsActive { get; set; } = true;

        public string Role { get; set; } = "Hospital";
        public DateTime CreatedDate { get; set; } = DateTime.UtcNow;

        public DateTime? UpdatedDate { get; set; }

        
        public string? ResetPasswordToken { get; set; }

        
        public DateTime? ResetPasswordExpiry { get; set; }

        public ICollection<Staff> Staffs { get; set; } = new List<Staff>();
    }
}