using System.ComponentModel.DataAnnotations;

namespace Hospital_Management.Models
{
    public class BaseEntity
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [EmailAddress]
        [MaxLength(150)]
        public string Email { get; set; } = string.Empty;
    }
}
