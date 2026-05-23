using System.ComponentModel.DataAnnotations;

namespace Hospital_Management.DTO
{
    public class HospitalDTO
    {
        [Required]
        [MaxLength(150)]
        public string HospitalName { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        [MaxLength(150)]
        public string Email { get; set; } = string.Empty;

        [Phone]
        [RegularExpression(@"^[6-9]\d{9}$",
        ErrorMessage = "Enter valid mobile number")]
        public string? PhoneNumber { get; set; }

        [Phone]
        [MaxLength(15)]
        public string? AlternatePhoneNumber { get; set; }

        [Required]
        [StringLength(15, MinimumLength = 8,
        ErrorMessage = "Password must be between 8 and 15 characters")]
        [RegularExpression(@"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[@$!%*?&]).+$",
        ErrorMessage = "Password must contain uppercase, lowercase, number and special character")]
        public string Password { get; set; }

        [Required]
        [Compare("Password", ErrorMessage = "Password and confirm password  not match")]
        public string ConfirmPassword { get; set; } = string.Empty;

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


        public DateTime CreatedDate { get; set; } = DateTime.UtcNow;


    }
}
